/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A sculptural 3D parametric torus knot weaves smoothly over and under itself in pure blackness, accentuated by perspective width falloff and rapid phase-chasing pulse highlights.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 },
    { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

// 3D segment distance helper
float sdCapsule2D(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
    return length(pa - ba * h);
}

// Evaluate 3D parametric curve point
vec3 getKnotPoint(float s, float rot) {
    float rCurve = 0.65 + 0.28 * cos(uKnotQ * s);
    vec3 pos = vec3(rCurve * cos(uKnotP * s), rCurve * sin(uKnotP * s), -0.32 * sin(uKnotQ * s)) * uScale;
    
    // 3-axis Euler tumble
    float c1 = cos(rot), s1 = sin(rot);
    float c2 = cos(rot * 0.7), s2 = sin(rot * 0.7);
    pos.yz = vec2(pos.y * c1 - pos.z * s1, pos.y * s1 + pos.z * c1);
    pos.xz = vec2(pos.x * c2 - pos.z * s2, pos.x * s2 + pos.z * c2);
    return pos;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float midKick = shapeAudio(uAudioMid) * 0.6;
    
    float rot = TIME * uSpeed;
    vec3 col = vec3(0.0);
    
    // Evaluate 40 discrete curve segments
    const int SEGMENTS = 40;
    float stepSize = 6.2831853 / float(SEGMENTS);
    
    vec3 prevPos = getKnotPoint(0.0, rot);
    vec2 prevProj = prevPos.xy / (prevPos.z + 2.5);
    
    for (int i = 1; i <= SEGMENTS; i++) {
        float s = float(i) * stepSize;
        vec3 curPos = getKnotPoint(s, rot);
        vec2 curProj = curPos.xy / (curPos.z + 2.5);
        
        float avgZ = (prevPos.z + curPos.z) * 0.5;
        float depthCue = clamp(0.55 + avgZ * 0.6, 0.15, 1.3);
        
        float dSeg = sdCapsule2D(uv, prevProj, curProj);
        float lineGlow = exp(-dSeg * dSeg / (uTubeRadius * uTubeRadius * 1.5)) * depthCue;
        
        // Phase-chasing pulse highlight
        float pulse = pow(sin(s * 2.0 - TIME * uSpeed * 4.0) * 0.5 + 0.5, 8.0) * (1.0 + midKick * 3.0);
        vec3 segCol = mix(vec3(0.05, 0.8, 1.0), vec3(0.85, 0.15, 1.0), sin(s) * 0.5 + 0.5);
        segCol += vec3(1.0) * pulse * 0.8;
        
        col += segCol * lineGlow;
        
        prevPos = curPos;
        prevProj = curProj;
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
