/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "LABEL": "Reactor Core Mecha",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 2.5D Metallic Sci-Fi Reactor Core",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uTeeth", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 },
    { "NAME": "uCoreGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float sdGear(vec2 p, float r, float teeth, float t) {
    float a = atan(p.y, p.x) + t;
    float d = length(p);
    float tooth = sin(a * teeth) * 0.03;
    return abs(d - (r + tooth)) - 0.015;
}

vec3 hueShift(vec3 color, float hue) {
    const vec3 k = vec3(0.57735, 0.57735, 0.57735);
    float cosAngle = cos(hue * 6.2831853);
    return color * cosAngle + cross(k, color) * sin(hue * 6.2831853) + k * dot(k, color) * (1.0 - cosAngle);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioSurge = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.4;
    
    // Multi-stage gears
    float gear1 = sdGear(uv, 0.35, uTeeth, t);
    float gear2 = sdGear(uv, 0.22, uTeeth * 0.75, -t * 1.5);
    
    float r = length(uv);
    float core = smoothstep(0.12 + audioSurge, 0.0, r);
    
    // Pseudo 3D Normal Lighting
    vec3 lightPos = vec3(cos(t) * 0.5, sin(t) * 0.5, 0.8);
    vec3 norm = normalize(vec3(uv, sqrt(max(0.0, 1.0 - r * r))));
    vec3 lightDir = normalize(lightPos - vec3(uv, 0.0));
    float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
    
    vec3 cCyan = vec3(0.0, 0.8, 1.0);
    vec3 cOrange = vec3(1.0, 0.4, 0.0);
    
    float g1Glow = 0.003 / (abs(gear1) + 0.002);
    float g2Glow = 0.003 / (abs(gear2) + 0.002);
    
    vec3 col = cCyan * (g1Glow + g2Glow);
    col += cOrange * core * uCoreGlow * 2.0;
    col += vec3(spec) * 0.6;
    
    col = hueShift(col, hueShift);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
