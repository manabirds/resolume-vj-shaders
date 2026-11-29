/*{
  "DESCRIPTION": "Minimalist brutalist hydraulic grid for techno background visuals.",
  "CREDIT": "VJ Shader Specialist",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "monolithHeight", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "structuralPulse", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "industrialContrast", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "accentGlow", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float sdBox(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float map(vec3 p, out float id) {
    float spacing = 10.0 / gridDensity;
    vec2 cell = floor((p.xz + spacing * 0.5) / spacing);
    p.xz = mod(p.xz + spacing * 0.5, spacing) - spacing * 0.5;
    
    float hNoise = sin(cell.x * 1.3 + cell.y * 1.7 + TIME * speed * 2.0) * 0.5 + 0.5;
    hNoise += structuralPulse * sin(cell.x * 0.5 - cell.y * 0.5 + TIME * speed * 4.0) * 0.5;
    
    float h = (0.5 + hNoise * 1.5) * monolithHeight * 4.0;
    vec3 boxSize = vec3(spacing * 0.35, h, spacing * 0.35);
    vec3 boxPos = p - vec3(0.0, h - 2.0, 0.0);
    
    float dBox = sdBox(boxPos, boxSize);
    float groove = sin(p.y * 4.0) * 0.05;
    dBox -= groove;

    id = hNoise;
    return dBox * 0.8;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    vec3 ro = vec3(sin(t * 0.2) * 2.0, 3.0 + sin(t * 0.3), t * 4.0);
    vec3 target = ro + vec3(sin(t * 0.1) * 0.5, -0.3 + cos(t * 0.15) * 0.2, 4.0);
    
    vec3 ww = normalize(target - ro);
    vec3 uu = normalize(cross(vec3(0.0, 1.0, 0.0), ww));
    vec3 vv = cross(ww, uu);
    vec3 rd = normalize(uv.x * uu + uv.y * vv + 1.2 * ww);

    float d = 0.0;
    float tDist = 0.0;
    float maxDist = 40.0;
    float cellId = 0.0;
    
    for (int i = 0; i < 64; i++) {
        vec3 p = ro + rd * tDist;
        d = map(p, cellId);
        if (d < 0.002 || tDist > maxDist) break;
        tDist += d;
    }

    vec3 col = vec3(0.02);
    
    if (tDist < maxDist) {
        vec3 p = ro + rd * tDist;
        vec2 e = vec2(0.005, 0.0);
        float dummy;
        vec3 n = normalize(vec3(
            map(p + e.xyy, dummy) - map(p - e.xyy, dummy),
            map(p + e.yxy, dummy) - map(p - e.yxy, dummy),
            map(p + e.yyx, dummy) - map(p - e.yyx, dummy)
        ));
        
        vec3 lightDir = normalize(vec3(0.6, 0.8, -0.5));
        float diff = max(dot(n, lightDir), 0.0);
        float spec = pow(max(dot(reflect(-lightDir, n), -rd), 0.0), 16.0);
        
        float baseLum = pow(diff, industrialContrast) * 0.7 + spec * 0.5;
        vec3 baseCol = vec3(baseLum);
        
        vec3 accentCol = hsv2rgb(vec3(hueShift + cellId * 0.1, 0.85, 1.0));
        float rim = pow(1.0 - max(dot(-rd, n), 0.0), 3.0);
        
        col = mix(baseCol, accentCol, rim * accentGlow);
        col += accentCol * pow(cellId, 3.0) * accentGlow * 0.3;
        
        float fog = 1.0 - exp(-tDist * 0.04);
        col = mix(col, vec3(0.01, 0.01, 0.02), fog);
    }

    col = clamp(col, 0.0, 1.0);
    col = pow(col, vec3(1.2));
    
    gl_FragColor = vec4(col, 1.0);
}