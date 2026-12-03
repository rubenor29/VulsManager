// Codigo vibecodeado, usar con cuidado
import type { VulnInfo } from "@/models";

export type Severity = "CRITICAL" | "HIGH" | "MEDIUM" | "LOW" | "NONE";
type CvssVersion = "4.0" | "3" | "2" | "distro";

export type CategorizedCve = {
  id: string;
  vuln: VulnInfo;
  severity: Severity;
  score: number | null;
  source: string;
  cvssVersion: CvssVersion;
  description: string | null;
};

export type UnCategorizedCve = {
  id: string;
  vuln: VulnInfo;
};

export type SortedCves = {
  categorizedCve: CategorizedCve[];
  uncategorizedCve: UnCategorizedCve[];
};
