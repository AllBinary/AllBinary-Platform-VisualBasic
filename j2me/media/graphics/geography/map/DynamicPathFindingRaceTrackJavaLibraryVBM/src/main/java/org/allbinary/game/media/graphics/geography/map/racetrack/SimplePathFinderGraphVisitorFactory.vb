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

    Public Class SimplePathFinderGraphVisitorFactory
        Inherits PathFinderGraphVisitorFactoryBase
        Public f_edgeMinimum As Integer
        Public f_minPathWeight As Integer
        Public f_maxPathWeight As Integer
    

        Public Sub New(ByVal edgeMinimum As Integer, ByVal minPathWeight As Integer, ByVal maxPathWeight As Integer)
        Me.f_edgeMinimum = edgeMinimum
        Me.f_minPathWeight = minPathWeight
        Me.f_maxPathWeight = maxPathWeight
        End Sub
    

        Public Overloads Overrides Function getInstance(ByVal geographicMapInterface_ As BasicGeographicMap) As PathFinderGraphVisitorBase
        Return New BasePathFinderGraphVisitor(geographicMapInterface_, Me.f_edgeMinimum, Me.f_minPathWeight, Me.f_maxPathWeight)
        End Function
    End Class

End Namespace

