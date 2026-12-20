/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Chladni Standing Waves",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Chladni 2D standing-wave resonance filaments",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uModeN", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uModeM", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 12.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.005, "MAX": 0.1 },
    { "NAME": "uAudioSub", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

vec3 hueShift(vec3 color, float hue) {
    const vec3 k = vec3(0.57735, 0.57735, 0.57735);
    float cosAngle = cos(hue * 6.2831853);
    return color * cosAngle + cross(k, color) * sin(hue * 6.2831853) + k * dot(k, color) * (1.0 - cosAngle);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y) * uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(uAudioSub, 0.0, 1.0), 2.5) * 2.0;
    
    float a = sin(t);
    float b = cos(t);
    float n = uModeN + audioMod;
    float m = uModeM;
    
    float x = uv.x, y = uv.y;
    float f = a * sin(n * PI * x) * sin(m * PI * y) + b * sin(m * PI * x) * sin(n * PI * y);
    
    // Analytical Gradient for uniform width
    float dfdx = a * n * PI * cos(n * PI * x) * sin(m * PI * y) + b * m * PI * cos(m * PI * x) * sin(n * PI * y);
    float dfdy = a * m * PI * sin(n * PI * x) * cos(m * PI * y) + b * n * PI * sin(m * PI * x) * cos(n * PI * y);
    float gradLen = max(length(vec2(dfdx, dfdy)), 0.0001);
    
    float dist = abs(f) / gradLen;
    float line = smoothstep(uLineWidth, 0.0, dist);
    
    vec3 col = mix(vec3(0.0, 0.8, 1.0), vec3(0.9, 0.1, 0.8), sin(t) * 0.5 + 0.5) * line * 1.5;
    col = hueShift(col, hueShift);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
