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

    Public Class PathFinderGraphVisitorBase

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub visit(ByVal graph As Object, ByVal startPathFindingNodeList As BasicArrayList, ByVal endPathFindingNodeList As BasicArrayList)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Sub fixPath(ByVal startPathFindingNodeList As BasicArrayList, ByVal endPathFindingNodeList As BasicArrayList, ByVal pathList As BasicArrayList)
        Throw JR.toThrow(New JRuntimeException())
        End Sub
    

        Public Overridable Overloads Function isValid(ByVal graphPath As Object) As Boolean
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function getInvalidReason(ByVal graphPath As Object) As String
        Throw JR.toThrow(New JRuntimeException())
        End Function
    End Class

End Namespace

