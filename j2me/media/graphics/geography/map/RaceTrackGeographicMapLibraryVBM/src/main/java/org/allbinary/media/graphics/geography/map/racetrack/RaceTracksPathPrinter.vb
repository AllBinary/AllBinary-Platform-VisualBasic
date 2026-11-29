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

    Public Class RaceTracksPathPrinter

        Public Sub New()
        End Sub
    

        Public Overloads Sub printPath(ByVal list As BasicArrayList)
        Dim size As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            Dim anyType As Object = list.[get](index)
            PreLogUtil.put(JR.toString(New StringMaker().append("pathList.add(cellPositionFactory.getInstance").append(JR.toString(anyType)).append(");")), Me, "printPath")
        jcontinue1:
            index += 1
        Loop
        End If
        jbreak1:
        End Sub
    

        Public Overridable Overloads Sub printPaths(ByVal list As BasicArrayList)
        Dim size As Integer = list.size()
        If True Then
        Dim index As Integer = 0
        Do While index < size
            JSystem.f_out.println(JR.toString(New StringMaker().append(" Path ").appendint(index).append(CommonLabels.getInstance().f_COLON_SEP)))
            Me.printPath(CType(list.[get](index), BasicArrayList))
        jcontinue2:
            index += 1
        Loop
        End If
        jbreak2:
        End Sub
    End Class

End Namespace

