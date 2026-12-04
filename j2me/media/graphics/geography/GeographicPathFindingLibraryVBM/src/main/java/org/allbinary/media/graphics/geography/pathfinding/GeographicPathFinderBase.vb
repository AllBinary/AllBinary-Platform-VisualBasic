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

    Public Class GeographicPathFinderBase
        Public f_commonStrings As CommonStrings
        Public Shared f_NULL_GEOGRAPHIC_PATH_FINDER_BASE As GeographicPathFinderBase

        Shared Sub New()
            GeographicPathFinderBase.f_NULL_GEOGRAPHIC_PATH_FINDER_BASE = New GeographicPathFinderBase()
        End Sub

        Public Sub New()
            Me.jfields_GeographicPathFinderBase()
        End Sub

        Private Sub jfields_GeographicPathFinderBase()
            Me.f_commonStrings = CommonStrings.getInstance()
        End Sub
    

        Public Overridable Overloads Function searchTotalPath(ByVal startPathFindingNodeList As BasicArrayList, ByVal endPathFindingNodeList As BasicArrayList, ByVal totalPaths As Integer) As BasicArrayList
        Throw JR.toThrow(New JRuntimeException())
        End Function
    

        Public Overridable Overloads Function searchTotalPathN(ByVal startPathFindingNodeList As BasicArrayList, ByVal endPathFindingNodeList As BasicArrayList, ByVal totalPaths As Integer, ByVal multipassState_ As MultipassState) As BasicArrayList
        Throw JR.toThrow(New JRuntimeException())
        End Function
    End Class

End Namespace

