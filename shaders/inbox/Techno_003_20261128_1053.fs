/*{
  "DESCRIPTION": "Minimalist brutalist architecture raymarching with hydraulic motion for Industrial Techno.",
  "CREDIT": "VJ Shader Specialist",
  "ISFVSN": "2.0",
  "CATEGORIES": ["Techno", "Raymarching", "3D"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "hydraulic", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "bevel", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.05, "MAX": 1.0 },
    { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 }
  ]
}*/

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdBox(vec3 p, vec3 b, float r) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0)) - r;
}

float map(vec3 p) {
    float t = TIME * speed;
    vec3 q = p;
    float scale = mix(0.5, 1.5, complexity);
    
    vec2 gridId = floor(q.xz * scale);
    q.xz = (fract(q.xz * scale) - 0.5) / scale;
    
    float h = sin(gridId.x * 1.5 + gridId.y * 2.1 + t * 2.0) * hydraulic * 0.7;
    q.y -= h;
    
    float d = sdBox(q, vec3(0.38 / scale, 3.5, 0.38 / scale), bevel * 0.06);
    return d;
}

vec3 getNormal(vec3 p) {
    vec2 e = vec2(0.003, 0.0);
    return normalize(vec3(
        map(p + e.xyy) - map(p - e.xyy),
        map(p + e.yxy) - map(p - e.yxy),
        map(p + e.yyx) - map(p - e.yyx)
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed * 0.25;
    
    vec3 ro = vec3(sin(t) * 4.5, 3.0 + cos(t * 0.7) * 1.2, cos(t) * 4.5);
    vec3 ta = vec3(0.0, 0.0, 0.0);
    
    vec3 ww = normalize(ta - ro);
    vec3 uu = normalize(cross(ww, vec3(0.0, 1.0, 0.0)));
    vec3 vv = normalize(cross(uu, ww));
    vec3 rd = normalize(uv.x * uu + uv.y * vv + 1.2 * ww);
    
    float tMat = 0.0;
    float d = 0.0;
    for (int i = 0; i < 48; i++) {
        vec3 p = ro + rd * tMat;
        d = map(p);
        tMat += d;
        if (d < 0.001 || tMat > 20.0) break;
    }
    
    vec3 col = vec3(0.015);
    
    if (tMat < 20.0) {
        vec3 p = ro + rd * tMat;
        vec3 n = getNormal(p);
        
        vec3 lightDir = normalize(vec3(0.6, 1.2, -0.8));
        float diff = max(dot(n, lightDir), 0.0);
        diff = pow(diff, mix(0.8, 2.5, contrast));
        
        float spec = pow(max(dot(reflect(-lightDir, n), -rd), 0.0), 16.0);
        float fresnel = pow(1.0 - max(dot(n, -rd), 0.0), 3.0);
        
        float scale = mix(0.5, 1.5, complexity);
        vec2 cell = fract(p.xz * scale);
        float edgeDist = min(min(cell.x, 1.0 - cell.x), min(cell.y, 1.0 - cell.y));
        float line = smoothstep(0.03, 0.0, edgeDist);
        
        vec3 baseCol = vec3(0.12, 0.14, 0.16);
        vec3 accentColor = hsv2rgb(vec3(hueShift, 0.85, 1.0));
        
        col = baseCol * diff + spec * 0.4 + fresnel * vec3(0.25);
        col += line * accentColor * glow * 1.8;
        
        float fog = exp(-tMat * 0.1);
        col = mix(vec3(0.01, 0.01, 0.02), col, fog);
    }
    
    vec3 bgGlow = hsv2rgb(vec3(hueShift, 0.8, glow * 0.15));
    col += bgGlow * (1.0 / (1.0 + tMat * 0.15));
    
    float luma = max(col.r, max(col.g, col.b));
    gl_FragColor = vec4(col, clamp(luma * 1.4, 0.0, 1.0));
}