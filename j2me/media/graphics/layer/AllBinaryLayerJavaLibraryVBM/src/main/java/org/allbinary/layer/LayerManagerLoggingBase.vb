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

    Public Class LayerManagerLoggingBase

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub append(ByVal layerInterface_ As AllBinaryLayer)
        End Sub
    

        Public Overridable Overloads Sub appendAt(ByVal layerInterface_ As AllBinaryLayer, ByVal index As Integer)
        End Sub
    

        Public Overridable Overloads Sub remove(ByVal layerInterface_ As AllBinaryLayer)
        End Sub
    

        Public Overridable Overloads Sub removeResult(ByVal layerManager_ As LayerManager, ByVal layerInterface_ As AllBinaryLayer, ByVal result As Boolean)
        End Sub
    

        Public Overridable Overloads Sub clear()
        End Sub
    End Class

End Namespace

