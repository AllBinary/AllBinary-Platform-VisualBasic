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

    Public Class GLUtil
        Public f_BYTES_PER_FLOAT As Integer
        Public f_NULL_FLOAT_BUFFER As FloatBuffer
        Public Shared f_instance As GLUtil

        Shared Sub New()
            GLUtil.f_instance = New GLUtil()
        End Sub

        Public Sub New()
            Me.jfields_GLUtil()
        End Sub

        Private Sub jfields_GLUtil()
            Me.f_BYTES_PER_FLOAT = 4
            Me.f_NULL_FLOAT_BUFFER = ByteBuffer.allocateDirect(0).asFloatBuffer()
        End Sub
    

        Public Shared Overloads Function getInstance() As GLUtil
        Return GLUtil.f_instance
        End Function
    

        Public Overridable Overloads Function makeFloatBuffer3(ByVal p_a As Single, ByVal p_b As Single, ByVal p_c As Single) As FloatBuffer
        Dim b As ByteBuffer = ByteBuffer.allocateDirect(3 * Me.f_BYTES_PER_FLOAT)
        b.order(ByteOrder.nativeOrder())
        Dim buffer_ As FloatBuffer = b.asFloatBuffer()
        buffer_.put(p_a)
        buffer_.put(p_b)
        buffer_.put(p_c)
        Me.position(buffer_, 0)
        Return buffer_
        End Function
    

        Public Overridable Overloads Function makeFloatBuffer4(ByVal p_a As Single, ByVal p_b As Single, ByVal p_c As Single, ByVal p_d As Single) As FloatBuffer
        Dim b As ByteBuffer = ByteBuffer.allocateDirect(4 * Me.f_BYTES_PER_FLOAT)
        b.order(ByteOrder.nativeOrder())
        Dim buffer_ As FloatBuffer = b.asFloatBuffer()
        buffer_.put(p_a)
        buffer_.put(p_b)
        buffer_.put(p_c)
        buffer_.put(p_d)
        Me.position(buffer_, 0)
        Return buffer_
        End Function
    

        Public Overridable Overloads Function makeFloatBuffer(ByVal byteBuffer As ByteBuffer) As FloatBuffer
        Dim b As ByteBuffer = ByteBuffer.allocateDirect(byteBuffer.limit() * Me.f_BYTES_PER_FLOAT)
        b.order(ByteOrder.nativeOrder())
        Dim buffer_ As FloatBuffer = b.asFloatBuffer()
        Dim unsigned As Integer = 0
        Dim v As Single = 0.0F
        Do While byteBuffer.hasRemaining()
            unsigned = (CInt(byteBuffer.[get]())) And &HFF
            v = (CSng(unsigned)) / 255.0F
            buffer_.put(v)
        jcontinue1:
        Loop
        jbreak1:
        Me.position(buffer_, 0)
        Return buffer_
        End Function
    

        Public Overridable Overloads Function position(ByVal buffer_ As Buffer, ByVal newPosition As Integer) As Buffer
        Return buffer_.position(newPosition)
        End Function
    

        Public Overridable Overloads Sub rotateUVs(ByVal uvs As Single(), ByVal angleDegrees As Single, ByVal pivotU As Single, ByVal pivotV As Single)
        Dim angleRad As Double = JMath.toRadians(CDbl(angleDegrees))
        Dim cosA As Double = JMath.cos(angleRad)
        Dim sinA As Double = JMath.sin(angleRad)
        If True Then
        Dim i As Integer = 0
        Do While i < uvs.Length
            Dim u As Single = uvs(i)
            Dim v As Single = uvs(i + 1)
            Dim du As Single = u - pivotU
            Dim dv As Single = v - pivotV
            Dim ru As Single = (CSng(((du * cosA) - (dv * sinA)))) + pivotU
            Dim rv As Single = (CSng(((du * sinA) + (dv * cosA)))) + pivotV
            uvs(i) = ru
            uvs(i + 1) = rv
        jcontinue2:
            i = i + 2
        Loop
        End If
        jbreak2:
        End Sub
    End Class

End Namespace

