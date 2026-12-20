/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "3D Torus Knot Tube",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D parametric torus knot neon tube",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 },
    { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 },
    { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

vec3 getKnotPoint(float theta, float p, float q) {
    float r = 0.5 * (2.0 + sin(q * theta));
    return vec3(r * cos(p * theta), r * sin(p * theta), 0.5 * cos(q * theta));
}

vec3 hueShift(vec3 color, float hue) {
    const vec3 k = vec3(0.57735, 0.57735, 0.57735);
    float cosAngle = cos(hue * 6.2831853);
    return color * cosAngle + cross(k, color) * sin(hue * 6.2831853) + k * dot(k, color) * (1.0 - cosAngle);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioSpec = pow(clamp(uAudioMid, 0.0, 1.0), 2.5) * 0.5;
    
    // 3D Rotations
    mat3 rotX = mat3(1.0, 0.0, 0.0, 0.0, cos(t), -sin(t), 0.0, sin(t), cos(t));
    mat3 rotY = mat3(cos(t * 0.7), 0.0, sin(t * 0.7), 0.0, 1.0, 0.0, -sin(t * 0.7), 0.0, cos(t * 0.7));
    mat3 rot = rotY * rotX;
    
    float minDist = 1000.0;
    float minZ = 0.0;
    
    for (int i = 0; i < 40; i++) {
        float theta1 = (float(i) / 40.0) * 2.0 * PI;
        float theta2 = (float(i + 1) / 40.0) * 2.0 * PI;
        
        vec3 p1 = rot * (getKnotPoint(theta1, uKnotP, uKnotQ) * uScale);
        vec3 p2 = rot * (getKnotPoint(theta2, uKnotP, uKnotQ) * uScale);
        
        // Perspective Projection
        vec2 proj1 = p1.xy / (p1.z + 2.5);
        vec2 proj2 = p2.xy / (p2.z + 2.5);
        
        vec2 pa = uv - proj1, ba = proj2 - proj1;
        float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
        float d = length(pa - ba * h);
        
        if (d < minDist) {
            minDist = d;
            minZ = mix(p1.z, p2.z, h);
        }
    }
    
    float glow = uTubeRadius / (max(minDist, 0.0001) + 0.001);
    float zDepth = smoothstep(-1.0, 1.0, minZ);
    
    vec3 cCyan = vec3(0.0, 0.9, 1.0);
    vec3 cViolet = vec3(0.6, 0.0, 1.0);
    vec3 col = mix(cViolet, cCyan, zDepth) * glow * (1.0 + audioSpec);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = hueShift(col, hueShift);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
