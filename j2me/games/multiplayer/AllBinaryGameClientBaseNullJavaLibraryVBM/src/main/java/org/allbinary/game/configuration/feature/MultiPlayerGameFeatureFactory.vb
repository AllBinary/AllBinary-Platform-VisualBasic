' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class MultiPlayerGameFeatureFactory
        Public Shared f_instance As MultiPlayerGameFeatureFactory

        Shared Sub New()
            MultiPlayerGameFeatureFactory.f_instance = New MultiPlayerGameFeatureFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As MultiPlayerGameFeatureFactory
        Return MultiPlayerGameFeatureFactory.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub addCommands(ByVal anyType As Object)
        Dim gameCommandsFactory_ As GameCommandsFactory = GameCommandsFactory.getInstance()
        Dim canvas_ As Canvas = CType(anyType, Canvas)
        canvas_.addCommand(gameCommandsFactory_.f_QUIT_COMMAND)
        End Sub
    End Class

End Namespace

