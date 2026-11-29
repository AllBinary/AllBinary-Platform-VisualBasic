' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class NullGL10
        Implements GL10
        Public Shared f_NULL_GL10 As NullGL10

        Shared Sub New()
            NullGL10.f_NULL_GL10 = New NullGL10()
        End Sub

        Public Sub New()
        End Sub

        Private Sub jimpl_GL10_glActiveTexture_1(ByVal jp0 As Integer) Implements GL10.glActiveTexture
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glAlphaFunc_2(ByVal jp0 As Integer, ByVal jp1 As Single) Implements GL10.glAlphaFunc
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glBindTexture_3(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glBindTexture
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glBlendFunc_4(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glBlendFunc
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glClear_5(ByVal jp0 As Integer) Implements GL10.glClear
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glClearColor_6(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single) Implements GL10.glClearColor
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glClearDepthf_7(ByVal jp0 As Single) Implements GL10.glClearDepthf
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glClearStencil_8(ByVal jp0 As Integer) Implements GL10.glClearStencil
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glClientActiveTexture_9(ByVal jp0 As Integer) Implements GL10.glClientActiveTexture
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glColor4f_10(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single) Implements GL10.glColor4f
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glColorMask_11(ByVal jp0 As Boolean, ByVal jp1 As Boolean, ByVal jp2 As Boolean, ByVal jp3 As Boolean) Implements GL10.glColorMask
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glColorPointer_12(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Buffer) Implements GL10.glColorPointer
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glCompressedTexImage2D_13(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Buffer) Implements GL10.glCompressedTexImage2D
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glCompressedTexSubImage2D_14(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Integer, ByVal jp8 As Buffer) Implements GL10.glCompressedTexSubImage2D
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glCopyTexImage2D_15(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Integer) Implements GL10.glCopyTexImage2D
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glCopyTexSubImage2D_16(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Integer) Implements GL10.glCopyTexSubImage2D
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glCullFace_17(ByVal jp0 As Integer) Implements GL10.glCullFace
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glDeleteTextures_18(ByVal jp0 As Integer, ByVal jp1 As Integer(), ByVal jp2 As Integer) Implements GL10.glDeleteTextures
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glDeleteTextures_19(ByVal jp0 As Integer, ByVal jp1 As IntBuffer) Implements GL10.glDeleteTextures
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glDepthFunc_20(ByVal jp0 As Integer) Implements GL10.glDepthFunc
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glDepthMask_21(ByVal jp0 As Boolean) Implements GL10.glDepthMask
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glDepthRangef_22(ByVal jp0 As Single, ByVal jp1 As Single) Implements GL10.glDepthRangef
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glDisable_23(ByVal jp0 As Integer) Implements GL10.glDisable
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glDisableClientState_24(ByVal jp0 As Integer) Implements GL10.glDisableClientState
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glDrawArrays_25(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glDrawArrays
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glDrawElements_26(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Buffer) Implements GL10.glDrawElements
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glEnable_27(ByVal jp0 As Integer) Implements GL10.glEnable
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glEnableClientState_28(ByVal jp0 As Integer) Implements GL10.glEnableClientState
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glFinish_29() Implements GL10.glFinish
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glFlush_30() Implements GL10.glFlush
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glFogf_31(ByVal jp0 As Integer, ByVal jp1 As Single) Implements GL10.glFogf
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glFogfv_32(ByVal jp0 As Integer, ByVal jp1 As Single(), ByVal jp2 As Integer) Implements GL10.glFogfv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glFogfv_33(ByVal jp0 As Integer, ByVal jp1 As FloatBuffer) Implements GL10.glFogfv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glFrontFace_34(ByVal jp0 As Integer) Implements GL10.glFrontFace
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glFrustumf_35(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single, ByVal jp4 As Single, ByVal jp5 As Single) Implements GL10.glFrustumf
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glGenTextures_36(ByVal jp0 As Integer, ByVal jp1 As Integer(), ByVal jp2 As Integer) Implements GL10.glGenTextures
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glGenTextures_37(ByVal jp0 As Integer, ByVal jp1 As IntBuffer) Implements GL10.glGenTextures
            Throw New JUnsupportedOperationException()
        End Sub

        Private Function jimpl_GL10_glGetError_38() As Integer Implements GL10.glGetError
            Throw New JUnsupportedOperationException()
        End Function

        Private Sub jimpl_GL10_glGetIntegerv_39(ByVal jp0 As Integer, ByVal jp1 As Integer(), ByVal jp2 As Integer) Implements GL10.glGetIntegerv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glGetIntegerv_40(ByVal jp0 As Integer, ByVal jp1 As IntBuffer) Implements GL10.glGetIntegerv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Function jimpl_GL10_glGetString_41(ByVal jp0 As Integer) As String Implements GL10.glGetString
            Throw New JUnsupportedOperationException()
        End Function

        Private Sub jimpl_GL10_glHint_42(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glHint
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLightModelf_43(ByVal jp0 As Integer, ByVal jp1 As Single) Implements GL10.glLightModelf
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLightModelfv_44(ByVal jp0 As Integer, ByVal jp1 As Single(), ByVal jp2 As Integer) Implements GL10.glLightModelfv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLightModelfv_45(ByVal jp0 As Integer, ByVal jp1 As FloatBuffer) Implements GL10.glLightModelfv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLightf_46(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single) Implements GL10.glLightf
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLightfv_47(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single(), ByVal jp3 As Integer) Implements GL10.glLightfv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLightfv_48(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As FloatBuffer) Implements GL10.glLightfv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLineWidth_49(ByVal jp0 As Single) Implements GL10.glLineWidth
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLoadIdentity_50() Implements GL10.glLoadIdentity
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLoadMatrixf_51(ByVal jp0 As Single(), ByVal jp1 As Integer) Implements GL10.glLoadMatrixf
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLoadMatrixf_52(ByVal jp0 As FloatBuffer) Implements GL10.glLoadMatrixf
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glLogicOp_53(ByVal jp0 As Integer) Implements GL10.glLogicOp
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glMaterialf_54(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single) Implements GL10.glMaterialf
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glMaterialfv_55(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single(), ByVal jp3 As Integer) Implements GL10.glMaterialfv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glMaterialfv_56(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As FloatBuffer) Implements GL10.glMaterialfv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glMatrixMode_57(ByVal jp0 As Integer) Implements GL10.glMatrixMode
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glMultMatrixf_58(ByVal jp0 As Single(), ByVal jp1 As Integer) Implements GL10.glMultMatrixf
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glMultMatrixf_59(ByVal jp0 As FloatBuffer) Implements GL10.glMultMatrixf
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glMultiTexCoord4f_60(ByVal jp0 As Integer, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single, ByVal jp4 As Single) Implements GL10.glMultiTexCoord4f
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glNormal3f_61(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single) Implements GL10.glNormal3f
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glNormalPointer_62(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Buffer) Implements GL10.glNormalPointer
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glOrthof_63(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single, ByVal jp4 As Single, ByVal jp5 As Single) Implements GL10.glOrthof
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glPixelStorei_64(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glPixelStorei
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glPointSize_65(ByVal jp0 As Single) Implements GL10.glPointSize
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glPolygonOffset_66(ByVal jp0 As Single, ByVal jp1 As Single) Implements GL10.glPolygonOffset
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glPopMatrix_67() Implements GL10.glPopMatrix
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glPushMatrix_68() Implements GL10.glPushMatrix
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glReadPixels_69(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Buffer) Implements GL10.glReadPixels
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glRotatef_70(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single, ByVal jp3 As Single) Implements GL10.glRotatef
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glRotatex_71(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements GL10.glRotatex
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glSampleCoverage_72(ByVal jp0 As Single, ByVal jp1 As Boolean) Implements GL10.glSampleCoverage
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glScalef_73(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single) Implements GL10.glScalef
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glScalex_74(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glScalex
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glScissor_75(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements GL10.glScissor
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glShadeModel_76(ByVal jp0 As Integer) Implements GL10.glShadeModel
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glStencilFunc_77(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glStencilFunc
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glStencilMask_78(ByVal jp0 As Integer) Implements GL10.glStencilMask
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glStencilOp_79(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glStencilOp
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glTexCoordPointer_80(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Buffer) Implements GL10.glTexCoordPointer
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glTexEnvf_81(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single) Implements GL10.glTexEnvf
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glTexEnvfv_82(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single(), ByVal jp3 As Integer) Implements GL10.glTexEnvfv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glTexEnvfv_83(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As FloatBuffer) Implements GL10.glTexEnvfv
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glTexImage2D_84(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Integer, ByVal jp8 As Buffer) Implements GL10.glTexImage2D
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glTexParameterf_85(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Single) Implements GL10.glTexParameterf
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glTexParameteri_86(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer) Implements GL10.glTexParameteri
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glTexSubImage2D_87(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer, ByVal jp4 As Integer, ByVal jp5 As Integer, ByVal jp6 As Integer, ByVal jp7 As Integer, ByVal jp8 As Buffer) Implements GL10.glTexSubImage2D
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glTranslatef_88(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single) Implements GL10.glTranslatef
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glVertexPointer_89(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Buffer) Implements GL10.glVertexPointer
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glViewport_90(ByVal jp0 As Integer, ByVal jp1 As Integer, ByVal jp2 As Integer, ByVal jp3 As Integer) Implements GL10.glViewport
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glBegin_91(ByVal jp0 As Integer) Implements GL10.glBegin
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glEnd_92() Implements GL10.glEnd
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glVertex3f_93(ByVal jp0 As Single, ByVal jp1 As Single, ByVal jp2 As Single) Implements GL10.glVertex3f
            Throw New JUnsupportedOperationException()
        End Sub

        Private Sub jimpl_GL10_glPolygonMode_94(ByVal jp0 As Integer, ByVal jp1 As Integer) Implements GL10.glPolygonMode
            Throw New JUnsupportedOperationException()
        End Sub
    End Class

End Namespace

