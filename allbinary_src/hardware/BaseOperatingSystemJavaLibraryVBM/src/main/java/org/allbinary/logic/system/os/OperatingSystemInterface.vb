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

    Public Interface OperatingSystemInterface
        Overloads Function getName() As String
        Overloads Function getVersion() As String
        Overloads Function getArch() As String
        Overloads Function getCharacterSet() As CharacterSet
        Overloads Function isOverScan() As Boolean
        Overloads Function getOverScanXPercent() As Integer
        Overloads Function getOverScanYPercent() As Integer
        Overloads Function isScalable() As Boolean
        Overloads Function isAutoHide() As Boolean
    End Interface

End Namespace

