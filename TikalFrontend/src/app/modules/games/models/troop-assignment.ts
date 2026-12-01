export type TroopType = 'Leader' | 'Worker';

export type TroopAssignment = {
  troopType: TroopType;
  count: number;
  userId: string;
};
