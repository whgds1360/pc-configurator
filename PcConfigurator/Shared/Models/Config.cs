namespace PcConfigurator.Shared.Models;

[Table("configs")]
public class Config
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("user_login")]
    public string UserLogin { get; set; } = string.Empty;
    [ForeignKey(nameof(UserLogin))]
    public User User { get; set; } = null!;

    [MaxLength(100)]
    [Column("name")]
    public string Name { get; set; } = string.Empty;

    [Column("cpu_id")]
    public int CpuId { get; set; }
    [ForeignKey(nameof(CpuId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Cpu Cpu { get; set; } = null!;

    [Column("gpu_id")]
    public int GpuId { get; set; }
    [ForeignKey(nameof(GpuId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Gpu Gpu { get; set; } = null!;

    [Column("motherboard_id")]
    public int MotherboardId { get; set; }
    [ForeignKey(nameof(MotherboardId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Motherboard Motherboard { get; set; } = null!;

    [Column("power_unit_id")]
    public int PowerUnitId { get; set; }
    [ForeignKey(nameof(PowerUnitId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public PowerUnit PowerUnit { get; set; } = null!;

    [Column("ram_id")]
    public int RamId { get; set; }
    [ForeignKey(nameof(RamId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Ram Ram { get; set; } = null!;

    [Column("pc_case_id")]
    public int PcCaseId { get; set; }
    [ForeignKey(nameof(PcCaseId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public PcCase pcCase { get; set; } = null!;    

    [Column("cooler_id")]
    public int CoolerId { get; set; }
    [ForeignKey(nameof(CoolerId))]
    [DeleteBehavior(DeleteBehavior.Restrict)]
    public Cooler Cooler { get; set; } = null!;
}