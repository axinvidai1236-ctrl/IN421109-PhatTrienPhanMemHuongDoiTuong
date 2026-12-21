using EduHub.Ch01.Domain;

const string Separator = "----------------------------------------";
const int WorkshopCapacity = 50;

static void PrintSection(string title)
{
    Console.WriteLine($"\n{Separator}");
    Console.WriteLine(title);
    Console.WriteLine(Separator);
}

Console.WriteLine("=== EduHub — Club & Event Management ===");

PrintSection("1. Thông tin câu lạc bộ");
var techClub = Club.Create("Tech Club", "Câu lạc bộ công nghệ dành cho sinh viên yêu thích lập trình và AI.");
Console.WriteLine($"CLB: {techClub.Name}");
Console.WriteLine($"Mô tả: {techClub.Description}");

PrintSection("2. Thành viên câu lạc bộ");
var member1 = Member.Create("Phạm Minh Khoa", "khoa.pm@student.edu.vn", "SV24001");
var member2 = Member.Create("Đỗ Thảo Vy", "vy.dt@student.edu.vn", "SV24002");
var member3 = Member.Create("Võ Quốc Huy", "huy.vq@student.edu.vn", "SV24003");

var members = new[] { member1, member2, member3 };
foreach (var member in members)
{
    techClub.AddMember(member);
    Console.WriteLine($"- {member} | {member.Email} | Hoạt động: {member.IsActive()}");
}
Console.WriteLine($"Tổng số thành viên: {techClub.MemberCount()}");

PrintSection("3. Sự kiện");
var workshop = Event.Create(
    techClub.Id,
    "Workshop AI",
    DateTime.Now.AddDays(5),
    WorkshopCapacity,
    isOnline: false);
Console.WriteLine($"Sự kiện: {workshop.Title}");
Console.WriteLine($"Thời gian: {workshop.Date:dd/MM/yyyy HH:mm} | Trực tuyến: {workshop.IsOnline} | Sức chứa: {workshop.Capacity}");

PrintSection("4. Đăng ký và xác nhận");
var registrations = new List<Registration>();
foreach (var member in members.Take(2))
{
    if (!workshop.HasCapacity(registrations.Count))
    {
        Console.WriteLine($"Sự kiện đã đủ chỗ cho {member}.");
        continue;
    }

    var registration = Registration.Create(member.Id, workshop.Id);
    Console.WriteLine($"{member} -> tạo phiếu ({registration.Status})");
    registration.Confirm();
    Console.WriteLine($"{member} -> sau xác nhận ({registration.Status})");
    registrations.Add(registration);
}

PrintSection("5. Check-in");
var checkIns = new List<CheckIn>
{
    CheckIn.Create(registrations[0], CheckInMethod.QrCode)
};
Console.WriteLine(checkIns[0].Summary());

PrintSection("6. Báo cáo tham dự");
Console.WriteLine($"CLB: {techClub.Name} | Sự kiện: {workshop.Title}");
Console.WriteLine($"Số đăng ký: {registrations.Count}/{workshop.Capacity}");
Console.WriteLine($"Số check-in: {checkIns.Count}");

var memberLookup = members.ToDictionary(m => m.Id);
foreach (var registration in registrations)
{
    var checkedIn = checkIns.Any(c => c.RegistrationId == registration.Id);
    var statusText = checkedIn ? "Đã check-in" : "Chưa check-in";
    Console.WriteLine($"- {memberLookup[registration.MemberId]}: {statusText}");
}

Console.WriteLine("\n✅ Demo complete!");
