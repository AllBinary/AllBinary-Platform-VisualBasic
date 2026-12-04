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

    Public Interface ColorRangeInterface
        Overloads Function getMinRed() As Integer
        Overloads Sub setMinRed(ByVal minRed As Integer)
        Overloads Function getMaxRed() As Integer
        Overloads Sub setMaxRed(ByVal maxRed As Integer)
        Overloads Function getMinGreen() As Integer
        Overloads Sub setMinGreen(ByVal minGreen As Integer)
        Overloads Function getMaxGreen() As Integer
        Overloads Sub setMaxGreen(ByVal maxGreen As Integer)
        Overloads Function getMinBlue() As Integer
        Overloads Sub setMinBlue(ByVal minBlue As Integer)
        Overloads Function getMaxBlue() As Integer
        Overloads Sub setMaxBlue(ByVal maxBlue As Integer)
        Overloads Function isInRange(ByVal color_ As Color) As Boolean
    End Interface

End Namespace

