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

    Public Class ColorFillPaintableFactory
        Public Shared f_instance As ColorFillPaintableFactory

        Shared Sub New()
            ColorFillPaintableFactory.f_instance = New ColorFillPaintableFactory()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ColorFillPaintableFactory
        Return ColorFillPaintableFactory.f_instance
        End Function
    

        Public Overridable Overloads Function getInstance(ByVal basicColor_ As BasicColor, ByVal forThreedCanvas As Boolean) As ColorFillBasePaintable
        Dim operatingSystem As GenericOperatingSystem = OperatingSystemFactory.getInstance().getOperatingSystemInstance()
        If operatingSystem.isOverScan() Then
            Return New OverScanColorFillPaintable(basicColor_)
        Else
            Return New ColorFillPaintable(basicColor_)
        End If
        End Function
    End Class

End Namespace

