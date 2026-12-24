using System.Collections.Generic;
using ZLinq;
using ZLinq.Linq;

namespace App.LiveLogic.Skill
{
	public sealed class SnapMemberTargetChecker : ISkillConditionChecker
	{
		private readonly bool _isEnabled;

		public SnapMemberTargetChecker(IReadOnlyList<ISkillMember> memberList, int memberSkillIndex, IReadOnlyList<IReadOnlySkillTarget> targetList)
		{
			if ((uint)memberSkillIndex >> 31 << 31 == 0)
			{
				int count = memberList.Count;
				if (targetList == null)
				{
					_isEnabled = false;
					return;
				}
				if (count <= memberSkillIndex)
				{
					_isEnabled = false;
					return;
				}
				if (targetList.Count != 0)
				{
					ISkillMember member = memberList[memberSkillIndex];
					_isEnabled = false;
					using ValueEnumerator<FromEnumerable<IReadOnlySkillTarget>, IReadOnlySkillTarget> valueEnumerator = targetList.AsValueEnumerable().GetEnumerator<FromEnumerable<IReadOnlySkillTarget>, IReadOnlySkillTarget>();
					IReadOnlySkillTarget current;
					do
					{
						bool flag = valueEnumerator.MoveNext();
						current = valueEnumerator.Current;
						if (!flag)
						{
							return;
						}
					}
					while (!current.IsTargetMember(member));
					_isEnabled = true;
					return;
				}
				_isEnabled = false;
			}
			else
			{
				_isEnabled = false;
			}
		}

		public bool Check(out int hitCount)
		{
			bool isEnabled = _isEnabled;
			hitCount = (isEnabled ? 1 : 0);
			return isEnabled;
		}

		public void Reset()
		{
		}
	}
}
