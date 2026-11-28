/*{
  "DESCRIPTION": "Minimalist brutalist hydraulic grid for Layer 3 Techno overlays.",
  "CREDIT": "VJ Shader Programmer",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "columnHeight", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentMonochrome", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 palette(float t, float hue) {
    vec3 a = vec3(0.5);
    vec3 b = vec3(0.5);
    vec3 c = vec3(1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hue;
    return a + b * cos(6.28318 * (c * t + d));
}

float sdBox(vec3 p, vec3 b) {
    vec3 q = abs(p) - b;
    return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float map(vec3 p, out vec3 cellID, float t) {
    vec2 spacing = vec2(2.0 / max(gridDensity, 0.1));
    vec2 id = floor((p.xz + spacing * 0.5) / spacing);
    p.xz = mod(p.xz + spacing * 0.5, spacing) - spacing * 0.5;
    
    float h = (sin(id.x * 0.8 + t * 2.0) * cos(id.y * 0.8 + t * 1.5) * 0.5 + 0.5) * columnHeight * 2.5 + 0.2;
    h += pulse * 0.4 * sin(length(id) * 0.8 - t * 3.0);
    
    cellID = vec3(id.x, h, id.y);
    return sdBox(p - vec3(0.0, h * 0.5 - 2.0, 0.0), vec3(spacing.x * 0.38, h * 0.5, spacing.y * 0.38));
}

vec3 calcNormal(vec3 p, float t) {
    vec3 dummy;
    float d = map(p, dummy, t);
    vec2 e = vec2(0.005, 0.0);
    return normalize(d - vec3(map(p - e.xyy, dummy, t), map(p - e.yxy, dummy, t), map(p - e.yyx, dummy, t)));
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    
    vec3 ro = vec3(0.0, 4.0, -6.0);
    vec3 target = vec3(0.0, 0.0, 0.0);
    vec3 ww = normalize(target - ro);
    vec3 uu = normalize(cross(ww, vec3(0.0, 1.0, 0.0)));
    vec3 vv = cross(uu, ww);
    vec3 rd = normalize(st.x * uu + st.y * vv + 1.2 * ww);
    
    ro.xz *= rot(sin(t * 0.15) * 0.25);
    
    float dO = 0.0;
    vec3 cellID = vec3(0.0);
    float accumGlow = 0.0;
    
    for(int i = 0; i < 50; i++) {
        vec3 p = ro + rd * dO;
        float dS = map(p, cellID, t);
        accumGlow += 0.008 / (abs(dS) + 0.015);
        dO += dS * 0.75;
        if(dS < 0.003 || dO > 25.0) break;
    }
    
    vec3 col = vec3(0.0);
    if(dO < 25.0) {
        vec3 p = ro + rd * dO;
        vec3 n = calcNormal(p, t);
        vec3 lightDir = normalize(vec3(0.6, 1.0, -0.4));
        float diff = max(dot(n, lightDir), 0.0);
        float rim = pow(1.0 - max(dot(-rd, n), 0.0), 3.0);
        
        vec3 colorAccent = palette(cellID.y * 0.3 + cellID.x * 0.1, hueShift);
        vec3 baseColor = mix(colorAccent, vec3(diff), accentMonochrome);
        
        col = baseColor * (diff * 0.75 + 0.25) + vec3(rim * 0.4);
        col += colorAccent * rim * edgeGlow;
        col *= exp(-0.1 * dO);
    }
    
    col += palette(length(st) + t * 0.2, hueShift) * accumGlow * edgeGlow * 0.02 * pulse;
    col = max(col - vec3(0.02), vec3(0.0));
    
    float luma = clamp(dot(col, vec3(0.299, 0.587, 0.114)) * 1.5, 0.0, 1.0);
    gl_FragColor = vec4(col, luma);
}