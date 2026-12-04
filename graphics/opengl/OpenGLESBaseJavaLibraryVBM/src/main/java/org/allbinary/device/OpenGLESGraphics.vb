' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Class OpenGLESGraphics
        Inherits Graphics
        Implements OpenGLSurfaceChangedInterface, GraphicsInterface
        Public f_commonStrings As CommonStrings
        Public f_gl As GL10

        Private Sub jfields_OpenGLESGraphics()
            Me.f_commonStrings = CommonStrings.getInstance()
            Me.f_gl = NullGL10.f_NULL_GL10
        End Sub
    

        Public Sub New()
            Me.jfields_OpenGLESGraphics()
        End Sub
    

        Public Overridable Overloads Sub updateGL(ByVal gl_ As GL)
        End Sub
    

        Public Overridable Overloads Sub [set](ByVal gl_ As GL)
        End Sub
    

        Public Overridable Overloads Sub init()
        End Sub
    

        Public Overridable Overloads Sub update()
        End Sub
    

        Public Overridable Overloads Sub setOrthoginalMode()
        End Sub
    

        Public Overridable Overloads Sub setCameraMode()
        End Sub
    

        Public Overridable Overloads Function getGl10() As GL10
        Return Me.f_gl
        End Function
    

        Public Overridable Overloads Sub setFontDebug(ByVal font_ As Font, ByVal fontDebug As FontDebugBase)
        Throw JR.toThrow(New JRuntimeException())
        End Sub

        Private Sub jimpl_OpenGLSurfaceChangedInterface_set_1(ByVal jp0 As GL) Implements OpenGLSurfaceChangedInterface.[set]
            Me.[set](jp0)
        End Sub

        Private Sub jimpl_GraphicsInterface_setFontDebug_1(ByVal jp0 As Font, ByVal jp1 As FontDebugBase) Implements GraphicsInterface.setFontDebug
            Me.setFontDebug(jp0, jp1)
        End Sub
    End Class

End Namespace

