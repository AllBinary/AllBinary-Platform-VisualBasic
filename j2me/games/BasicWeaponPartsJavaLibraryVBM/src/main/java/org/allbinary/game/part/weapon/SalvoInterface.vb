' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Interface SalvoInterface
        Overloads Sub process(ByVal allbinaryLayerManager As AllBinaryLayerManager, ByVal angle As Short, ByVal otherAngle As Short)
        Overloads Sub processScore(ByVal allbinaryLayerManager As AllBinaryLayerManager, ByVal angle As Short, ByVal otherAngle As Short, ByVal weaponProperties As WeaponProperties, ByVal scoreableInterface As ScoreableInterface)
    End Interface

End Namespace

