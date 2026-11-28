/*{
  "DESCRIPTION": "Minimalist brutalist architecture raymarching shader with hydraulic grid motion for Techno/Industrial VJ sets.",
  "CREDITS": "VJ Shader Programmer",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "density", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "hydraulicPulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "accentColor", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "wireframe", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float sdBox(vec3 p, vec3 b) {
    vec3 q = abs(p) - b;
    return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec2 map(vec3 p) {
    float t = TIME * speed;
    vec3 q = p;
    
    float spacing = 4.0 / max(0.1, density);
    q.xz = mod(q.xz + spacing * 0.5, spacing) - spacing * 0.5;
    
    // Vertical brutalist concrete pillars
    float d1 = sdBox(q, vec3(0.65, 8.0, 0.65));
    
    // Hydraulic cross-beams moving vertically
    vec3 qBeam = q;
    float offset = sin(p.z * 0.4 + t * 2.5) * hydraulicPulse * 1.8;
    qBeam.y += offset;
    float d2 = sdBox(qBeam, vec3(1.2, 0.15, 1.2));
    
    // Industrial pipes / structural beams
    float d3 = length(q.xy) - 0.12;
    
    float d = min(d1, d2);
    d = min(d, d3);
    
    float mat = (d == d2) ? 1.0 : 0.0;
    return vec2(d * 0.75, mat);
}

vec3 calcNormal(vec3 p) {
    vec2 e = vec2(0.002, 0.0);
    return normalize(vec3(
        map(p + e.xyy).x - map(p - e.xyy).x,
        map(p + e.yxy).x - map(p - e.yxy).x,
        map(p + e.yyx).x - map(p - e.yyx).x
    ));
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    
    // Camera setup
    vec3 ro = vec3(0.0, 1.0, t * 3.0);
    vec3 rd = normalize(vec3(st, 0.85));
    
    // Subtle camera tilt
    rd.xy *= rot(sin(t * 0.2) * 0.08);
    rd.xz *= rot(cos(t * 0.15) * 0.08);
    
    float dO = 0.0;
    float matId = 0.0;
    vec3 p = ro;
    
    // Raymarching loop
    for(int i = 0; i < 40; i++) {
        p = ro + rd * dO;
        vec2 res = map(p);
        dO += res.x;
        matId = res.y;
        if(res.x < 0.003 || dO > 35.0) break;
    }
    
    // Base shading & lighting
    vec3 col = vec3(0.03);
    
    if(dO < 35.0) {
        vec3 n = calcNormal(p);
        vec3 lightDir = normalize(vec3(0.5, 0.8, -0.6));
        
        // Stark directional light + ambient occlusion proxy
        float diff = max(dot(n, lightDir), 0.0);
        float ao = clamp(1.0 - (dO / 35.0), 0.0, 1.0);
        
        // High contrast monochrome concrete tone
        float shade = pow(diff * ao, 1.0 / max(0.1, contrast));
        col = vec3(shade * 0.85);
        
        // Accent glow on hydraulic components
        if(matId > 0.5) {
            vec3 accentRGB = hsv2rgb(vec3(hueShift, 0.85, 1.0));
            col += accentRGB * accentColor * 1.5;
        }
        
        // Edge / Wireframe enhancement
        float edge = length(fwidth(n));
        col += vec3(edge) * wireframe * 2.0;
    }
    
    // Industrial fog density
    float fog = exp(-dO * 0.06);
    col = mix(vec3(0.02, 0.02, 0.035), col, fog);
    
    // Smooth safe strobe pulse
    if(strobe > 0.01) {
        float pulse = sin(t * 20.0) * 0.5 + 0.5;
        col += vec3(pulse * strobe * 0.25);
    }
    
    // Layer 2 output (Solid background with full opacity)
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}