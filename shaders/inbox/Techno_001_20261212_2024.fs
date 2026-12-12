/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "pillarWidth", "TYPE": "float", "DEFAULT": 0.22, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "metallicRough", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentLaserColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.15, 1.0] }
  ]
}*/
float sdBox(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(loopT), sin(loopT));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
    
    vec3 col = vec3(0.0);
    
    // Sliding Brutalist Pillars & Blast Gates
    float numPillars = 6.0;
    float pIdx = floor(uv.x * numPillars);
    float pFract = fract(uv.x * numPillars) - 0.5;
    
    float slideY = sin(pIdx * 1.5 + loopT * 2.0) * 0.25;
    vec2 bPos = vec2(pFract, uv.y + slideY);
    float dPillar = sdBox(bPos, vec2(pillarWidth * 1.5, 0.75));
    
    // Monolithic metal shading
    if (dPillar < 0.0) {
        vec3 N = normalize(vec3(dFdx(dPillar), dFdy(dPillar), 0.25));
        vec3 L = normalize(vec3(tCircle.x * 0.6, 0.8, 0.8));
        float diff = max(dot(N, L), 0.0);
        float spec = pow(max(dot(N, normalize(L + vec3(0,0,1))), 0.0), 16.0) * metallicRough;
        
        vec3 metal = vec3(0.15, 0.16, 0.18) + vec3(0.5) * diff + vec3(0.9) * spec;
        // Brushed horizontal grooves
        float grooves = sin(uv.y * 180.0) * 0.06;
        col = metal + vec3(grooves);
    }
    
    // Pulsing Industrial Laser Edge & Center Seam
    float laserEdges = smoothstep(0.02, 0.0, abs(dPillar));
    float centerSeam = smoothstep(0.008, 0.0, abs(uv.x));
    
    vec3 laser = accentLaserColor.rgb * (laserEdges * 1.5 + centerSeam * 2.0 * (1.0 + beat));
    laser += accentLaserColor.rgb * (0.01 / (abs(dPillar) + 0.015)) * glowIntensity;
    col += laser;
    
    if (hueShift > 0.001) {
        float ang = hueShift * 6.2831853;
        mat3 rot = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
                   mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) * cos(ang) +
                   mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203) * sin(ang);
        col = clamp(rot * col, 0.0, 3.0);
    }
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
