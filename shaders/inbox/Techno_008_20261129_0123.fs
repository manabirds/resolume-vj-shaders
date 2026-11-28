/*{
  "CREDIT": "VJ Shader",
  "DESCRIPTION": "Monolithic industrial hydraulic grid for Layer 2 backgrounds in Techno/Industrial VJ sets.",
  "CATEGORIES": ["Techno", "Architectural", "Raymarching"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "hydraulicHeight", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "starkContrast", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fogDensity", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "accentGlow", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdBox(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p) {
    float scale = 8.0 / gridDensity;
    vec2 id = floor((p.xz + scale * 0.5) / scale);
    p.xz = mod(p.xz + scale * 0.5, scale) - scale * 0.5;
    
    float h = (sin(id.x * 1.3 + id.y * 1.7 + TIME * speed * 2.0) * 0.5 + 0.5) * hydraulicHeight;
    h += (cos(id.x * 2.1 - id.y * 0.9 + TIME * speed * 1.2) * 0.5 + 0.5) * 0.5;
    
    vec3 boxDim = vec3(scale * 0.4, h + 0.2, scale * 0.4);
    float box = sdBox(p - vec3(0.0, boxDim.y - 3.0, 0.0), boxDim);
    float ground = p.y + 3.0;
    return min(box, ground);
}

vec3 calcNormal(vec3 p) {
    vec2 e = vec2(0.005, 0.0);
    return normalize(vec3(
        map(p + e.xyy) - map(p - e.xyy),
        map(p + e.yxy) - map(p - e.yxy),
        map(p + e.yyx) - map(p - e.yyx)
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    
    float t = TIME * speed * 0.15;
    vec3 ro = vec3(cos(t) * 10.0, 6.0 + sin(t * 0.5) * 2.0, sin(t) * 10.0);
    vec3 ta = vec3(0.0, -1.0, 0.0);
    
    vec3 ww = normalize(ta - ro);
    vec3 uu = normalize(cross(ww, vec3(0.0, 1.0, 0.0)));
    vec3 vv = cross(uu, ww);
    vec3 rd = normalize(uv.x * uu + uv.y * vv + 1.2 * ww);
    
    float tMat = 0.0;
    for(int i = 0; i < 48; i++) {
        float d = map(ro + rd * tMat);
        tMat += d;
        if(d < 0.003 || tMat > 35.0) break;
    } stroke;
    
    vec3 col = vec3(0.02);
    if(tMat < 35.0) {
        vec3 p = ro + rd * tMat;
        vec3 n = calcNormal(p);
        
        vec3 lightDir = normalize(vec3(0.6, 0.8, -0.4));
        float diff = max(dot(n, lightDir), 0.0);
        float amb = 0.12;
        
        diff = pow(diff, mix(1.0, 4.0, starkContrast));
        
        float rim = pow(1.0 - max(dot(-rd, n), 0.0), 3.0);
        vec3 accent = hsv2rgb(vec3(hueShift, 0.85, 1.0));
        
        col = vec3(amb + diff * 0.85);
        col = mix(col, accent, rim * accentGlow);
        col *= mix(vec3(0.4), vec3(1.0), clamp((p.y + 3.0) / 4.0, 0.0, 1.0));
    }
    
    float fog = 1.0 - exp(-tMat * fogDensity * 0.06);
    col = mix(col, vec3(0.01, 0.01, 0.02), fog);
    
    gl_FragColor = vec4(col, 1.0);
}