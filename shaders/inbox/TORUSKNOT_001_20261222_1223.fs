/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D Parametric Torus Knot Neon Tube",
  "TYPE": "generator",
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
vec3 knotPoint(float phi, float p, float q) {
    float r = 0.5 * (2.0 + sin(q * phi));
    return vec3(r * cos(p * phi), r * sin(p * phi), -cos(q * phi) * 0.6);
}

float distSeg(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= uScale;
    
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float cx = cos(t), sx = sin(t);
    mat3 rot = mat3(cx, 0.0, sx, 0.0, 1.0, 0.0, -sx, 0.0, cx);
    
    float minD = 100.0;
    float bestZ = 0.0;
    
    const int SEGS = 40;
    vec3 prevPos = rot * knotPoint(0.0, uKnotP, uKnotQ);
    vec2 prevProj = prevPos.xy / (prevPos.z + 2.5);
    
    for (int i = 1; i <= SEGS; i++) {
        float phi = float(i) * (6.2831853 / float(SEGS));
        vec3 pos = rot * knotPoint(phi, uKnotP, uKnotQ);
        vec2 proj = pos.xy / (pos.z + 2.5);
        
        float d = distSeg(uv, prevProj, proj);
        if (d < minD) {
            minD = d;
            bestZ = 0.5 * (pos.z + prevPos.z);
        }
        prevPos = pos;
        prevProj = proj;
    }
    
    float zAtten = clamp((bestZ + 1.2) * 0.6, 0.2, 1.2);
    float glow = uTubeRadius / (minD + uTubeRadius * 0.4);
    float spec = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.2, 1.0), zAtten) * glow * zAtten;
    col += vec3(1.0) * pow(glow, 3.0) * (1.0 + spec * 2.0);
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
