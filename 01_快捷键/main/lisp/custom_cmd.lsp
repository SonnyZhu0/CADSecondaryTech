; Single-hand shortcut LISP extension set.
; This file provides 50 command entry points for fast CAD operations.

(defun sh:togglevar (name / v)
  (setq v (getvar name))
  (if (= v 0)
    (setvar name 1)
    (setvar name 0)
  )
  (princ (strcat "\n" name "=" (itoa (getvar name))))
  (princ)
)

(defun sh:toggle-osmode ( / v)
  (setq v (getvar "OSMODE"))
  (if (= v 0)
    (setvar "OSMODE" 175)
    (setvar "OSMODE" 0)
  )
  (princ (strcat "\nOSMODE=" (itoa (getvar "OSMODE"))))
  (princ)
)

; 01-06: construction helpers
(defun c:KH () (command "_.XLINE" "_H"))
(defun c:KV () (command "_.XLINE" "_V"))
(defun c:XL () (command "_.XLINE"))
(defun c:KAO () (command "_.XLINE" "_A"))
(defun c:KBO () (command "_.XLINE" "_B"))
(defun c:KRO () (command "_.RAY"))

; 07-12: mode toggles
(defun c:TOO () (sh:togglevar "ORTHOMODE"))
(defun c:TPO () (sh:togglevar "POLARMODE"))
(defun c:TSO () (sh:toggle-osmode))
(defun c:TDO () (sh:togglevar "DYNMODE"))
(defun c:TGO () (sh:togglevar "GRIDMODE"))
(defun c:TNO () (sh:togglevar "SNAPMODE"))

; 13-17: zoom/view helpers
(defun c:ZEA () (command "_.ZOOM" "_E"))
(defun c:ZPR () (command "_.ZOOM" "_P"))
(defun c:ZWD () (command "_.ZOOM" "_W"))
(defun c:ZOB () (command "_.ZOOM" "_O"))
(defun c:ZSC () (command "_.ZOOM" "0.8X"))

; 18-27: layer helpers
(defun c:LAY0 () (setvar "CLAYER" "0") (princ "\nCurrent layer: 0") (princ))
(defun c:LDEF () (setvar "CLAYER" "Defpoints") (princ "\nCurrent layer: Defpoints") (princ))
(defun c:LISO () (command "_.LAYISO"))
(defun c:LUNI () (command "_.LAYUNISO"))
(defun c:LOFF () (command "_.LAYOFF"))
(defun c:LON () (command "_.LAYON"))
(defun c:LFRZ () (command "_.LAYFRZ"))
(defun c:LTHW () (command "_.LAYTHW"))
(defun c:LLOC () (command "_.LAYLCK"))
(defun c:LULK () (command "_.LAYULK"))

; 28-31: block/xref helpers
(defun c:BRS () (command "_.INSERT"))
(defun c:WBK () (command "_.WBLOCK"))
(defun c:ETR () (command "_.XATTACH"))
(defun c:EOV () (command "_.XREF" "_R"))

; 32-40: text/dim/edit helpers
(defun c:TXT1 () (command "_.TEXT"))
(defun c:TXT2 () (command "_.MTEXT"))
(defun c:TSTY () (command "_.STYLE"))
(defun c:DSTY () (command "_.DIMSTYLE"))
(defun c:DUPD () (command "_.DIMUPDATE"))
(defun c:DREA () (command "_.DIMREASSOCIATE"))
(defun c:MPR () (command "_.MATCHPROP"))
(defun c:QCH () (command "_.QSELECT"))
(defun c:OCL () (command "_.OVERKILL"))

; 41-45: cleanup/recovery helpers
(defun c:PGG () (command "_.-PURGE" "_A" "*" "_N"))
(defun c:ADT () (command "_.AUDIT" "_Y"))
(defun c:RCV () (command "_.RECOVER"))
(defun c:RSF () (command "_.REGEN"))
(defun c:RGA () (command "_.REGENALL"))

; 46-50: isolate/select helpers
(defun c:ISD () (command "_.ISOLATEOBJECTS"))
(defun c:UIS () (command "_.UNISOLATEOBJECTS"))
(defun c:HID () (command "_.HIDEOBJECTS"))
(defun c:UHD () (command "_.UNHIDEOBJECTS"))
(defun c:SELP () (command "_.SELECT" "_P"))

(princ "\n[custom_cmd.lsp] loaded: KH/KV/XL + 50 shortcut entries")
(princ)
