using ScriptUI;
using System.Collections.Generic;
using static Weapon.WeaponResources;

namespace Weapon;

public sealed class Entry : AScriptEntry
{
	protected override void OnInit()
	{
		Log.Info("Weapon Init");
		_controller.MainMenu.AddItem(new SubMenu("武器系统", GetOrCreateWeaponMenu));
		Log.Info("Weapon Init Finish");
	}

	private List<ExecuteItem> GetOrCreateGetWeaponMenu()
	{
		var items = new List<ExecuteItem>(WeaponInfos.Length);
		foreach (var info in WeaponInfos)
		{
			items.Add(new GetWeapon(info.Name, info));
		}
		return items;
	}

	private List<ExecuteItem> GetOrCreateWeaponMenu()
	{
		return
		[
			new SubMenu("获得武器", GetOrCreateGetWeaponMenu),
			new DropCurrentWeapon("丢弃当前武器"),
			new FillAmmo("加满弹药"),
			new CleanWeapons("擦拭武器耐久"),
			new PowerfullGuns("武器伤害大幅提高"),
			new PowerfullMelee("近战武器伤害增加"),
			new NoReload("不用装子弹"),
			new AutoCock("开火后自动上膛"),
			new TransportGuns("马上机枪", true, true),
			new TransportGuns("马上火炮", true, false),
			new TransportGuns("载具机枪", false, true),
			new TransportGuns("载具火炮", false, false),
		];
	}
}
