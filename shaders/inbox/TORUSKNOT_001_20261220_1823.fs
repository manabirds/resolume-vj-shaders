/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D parametric torus knot neon tube",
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
#define TWO_PI 6.28318530718

vec3 getKnotPos(float t, float p, float q) {
    float r = 0.5 + 0.25 * cos(q * t);
    return vec3(r * cos(p * t), r * sin(p * t), 0.25 * sin(q * t));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float tLoop = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    
    mat3 rotX = mat3(1, 0, 0, 0, cos(tLoop), -sin(tLoop), 0, sin(tLoop), cos(tLoop));
    mat3 rotY = mat3(cos(tLoop*0.7), 0, sin(tLoop*0.7), 0, 1, 0, -sin(tLoop*0.7), 0, cos(tLoop*0.7));
    mat3 rot = rotY * rotX;
    
    vec3 col = vec3(0.0);
    float minDist = 1e5;
    float bestZ = 0.0;
    
    float p = floor(uKnotP);
    float q = floor(uKnotQ);
    
    for (int i = 0; i < 40; i++) {
        float theta1 = (float(i) / 40.0) * TWO_PI;
        float theta2 = (float(i + 1) / 40.0) * TWO_PI;
        
        vec3 p1 = rot * (getKnotPos(theta1, p, q) * uScale);
        vec3 p2 = rot * (getKnotPos(theta2, p, q) * uScale);
        
        vec2 a = p1.xy; vec2 b = p2.xy;
        vec2 pa = uv - a, ba = b - a;
        float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
        float d = length(pa - ba * h);
        
        if (d < minDist) {
            minDist = d;
            bestZ = mix(p1.z, p2.z, h);
        }
    }
    
    float glow = uTubeRadius / (minDist + 0.001);
    float zDepth = smoothstep(-0.8, 0.8, bestZ);
    
    vec3 neon = mix(vec3(0.0, 0.9, 1.0), vec3(0.7, 0.2, 1.0), zDepth);
    float spec = pow(clamp(uAudioMid + audioMed, 0.0, 1.0), 2.5) * 2.0;
    col = (neon + vec3(spec)) * glow * (zDepth * 0.7 + 0.3);
    
    float luma = max(col.r, max(col.g, col.b));
    col = smoothstep(0.02, 0.08, luma) * (col / max(luma, 0.001));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
