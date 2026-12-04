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

    Public Class GraphicItemBuilder
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance(ByVal node_ As Node) As GraphicItemInterface
        Dim graphicItemName As String = node_.getNodeName()
        If JString.compareTo(graphicItemName, PointsDomUtil.getInstance().f_LINES) = 0 Then
            Return New LinesGraphicItem(node_)
        Else
            Throw JR.toThrow(New JException("Graphic Item Does Not Exist: " & JR.str(graphicItemName)))
        End If
        End Function
    End Class

End Namespace

