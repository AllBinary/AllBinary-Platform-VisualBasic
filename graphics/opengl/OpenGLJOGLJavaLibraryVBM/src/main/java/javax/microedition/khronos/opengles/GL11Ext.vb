' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

Namespace AllBinary

    Public Interface GL11Ext
        Inherits GL
        Overloads Sub glTexParameterfv(ByVal target As Integer, ByVal pname As Integer, ByVal param As Single(), ByVal offset As Integer)
        Overloads Sub glCurrentPaletteMatrixOES(ByVal matrixpaletteindex As Integer)
        Overloads Sub glDrawTexfOES(ByVal x As Single, ByVal y As Single, ByVal z As Single, ByVal width As Single, ByVal height As Single)
        Overloads Sub glDrawTexfvOES(ByVal coords As Single(), ByVal offset As Integer)
        Overloads Sub glDrawTexfvOES(ByVal coords As FloatBuffer)
        Overloads Sub glDrawTexiOES(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer, ByVal width As Integer, ByVal height As Integer)
        Overloads Sub glDrawTexivOES(ByVal coords As Integer(), ByVal offset As Integer)
        Overloads Sub glDrawTexivOES(ByVal coords As IntBuffer)
        Overloads Sub glDrawTexsOES(ByVal x As Short, ByVal y As Short, ByVal z As Short, ByVal width As Short, ByVal height As Short)
        Overloads Sub glDrawTexsvOES(ByVal coords As Short(), ByVal offset As Integer)
        Overloads Sub glDrawTexsvOES(ByVal coords As ShortBuffer)
        Overloads Sub glDrawTexxOES(ByVal x As Integer, ByVal y As Integer, ByVal z As Integer, ByVal width As Integer, ByVal height As Integer)
        Overloads Sub glDrawTexxvOES(ByVal coords As Integer(), ByVal offset As Integer)
        Overloads Sub glDrawTexxvOES(ByVal coords As IntBuffer)
        Overloads Sub glEnable(ByVal cap As Integer)
        Overloads Sub glEnableClientState(ByVal array As Integer)
        Overloads Sub glLoadPaletteFromModelViewMatrixOES()
        Overloads Sub glMatrixIndexPointerOES(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal pointer As Buffer)
        Overloads Sub glMatrixIndexPointerOES(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal offset As Integer)
        Overloads Sub glWeightPointerOES(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal pointer As Buffer)
        Overloads Sub glWeightPointerOES(ByVal size As Integer, ByVal type As Integer, ByVal stride As Integer, ByVal offset As Integer)
        Class JStatic
        Public Const f_GL_MATRIX_INDEX_ARRAY_BUFFER_BINDING_OES As Integer = 35742
        Public Const f_GL_MATRIX_INDEX_ARRAY_OES As Integer = 34884
        Public Const f_GL_MATRIX_INDEX_ARRAY_POINTER_OES As Integer = 34889
        Public Const f_GL_MATRIX_INDEX_ARRAY_SIZE_OES As Integer = 34886
        Public Const f_GL_MATRIX_INDEX_ARRAY_STRIDE_OES As Integer = 34888
        Public Const f_GL_MATRIX_INDEX_ARRAY_TYPE_OES As Integer = 34887
        Public Const f_GL_MATRIX_PALETTE_OES As Integer = 34880
        Public Const f_GL_MAX_PALETTE_MATRICES_OES As Integer = 34882
        Public Const f_GL_MAX_VERTEX_UNITS_OES As Integer = 34468
        Public Const f_GL_TEXTURE_CROP_RECT_OES As Integer = 35741
        Public Const f_GL_WEIGHT_ARRAY_BUFFER_BINDING_OES As Integer = 34974
        Public Const f_GL_WEIGHT_ARRAY_OES As Integer = 34477
        Public Const f_GL_WEIGHT_ARRAY_POINTER_OES As Integer = 34476
        Public Const f_GL_WEIGHT_ARRAY_SIZE_OES As Integer = 34475
        Public Const f_GL_WEIGHT_ARRAY_STRIDE_OES As Integer = 34474
        Public Const f_GL_WEIGHT_ARRAY_TYPE_OES As Integer = 34473
        End Class
    End Interface

End Namespace

