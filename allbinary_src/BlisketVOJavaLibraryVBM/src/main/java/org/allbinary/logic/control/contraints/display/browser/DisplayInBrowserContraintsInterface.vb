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

    Public Interface DisplayInBrowserContraintsInterface
        Overloads Function isMountable() As Boolean
        Overloads Function isFrameable() As Boolean
        Overloads Function isQuickFrameable() As Boolean
        Overloads Sub setMountable(ByVal canBeMounted As Boolean)
        Overloads Sub setFrameable(ByVal canBeFramed As Boolean)
        Overloads Sub setQuickFrameable(ByVal canBeQuickFramed As Boolean)
        Overloads Sub setMountedLink(ByVal mountedLink As String)
        Overloads Function getMountedLink() As String
    End Interface

End Namespace

