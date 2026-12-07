/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed EDM Festival Neon Hexagon Gates Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 0.45, "MIN": -1.5, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.3, "MAX": 1.4 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "beamSpread", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.6, "MAX": 2.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.55, 1.0] }
  ]
}*/

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

float sdHexagon(vec2 p, float r) {
    const vec3 k = vec3(-0.866025404, 0.5, 0.577350269);
    p = abs(p);
    p -= 2.0 * min(dot(k.xy, p), 0.0) * k.xy;
    p -= vec2(clamp(p.x, -k.z * r, k.z * r), r);
    return length(p) * sign(p.y);
}

vec3 rgb2hsv(vec3 c) {
    vec4 K = vec4(0.0, -1.0 / 3.0, 2.0 / 3.0, -1.0);
    vec4 p = mix(vec4(c.bg, K.wz), vec4(c.gb, K.xy), step(c.b, c.g));
    vec4 q = mix(vec4(p.xyw, c.r), vec4(c.r, p.yzx), step(p.x, c.r));
    float d = q.x - min(q.w, q.y);
    float e = 1.0e-10;
    return vec3(abs(q.z + (q.w - q.y) / (6.0 * d + e)), d / (q.x + e), q.x);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    
    // Audio beat-sync pulse
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float bassImpact = (audioBass * 0.4) + beat * 0.25;
    
    float t = TIME * speed * 2.5;
    vec3 col = vec3(0.015, 0.01, 0.025); // Deep festival dark base
    
    // Multi-plane perspective loop rushing towards camera
    float totalGlow = 0.0;
    const int GATES = 28;
    for (int i = 1; i <= GATES; i++) {
        float fi = float(i);
        // Depth offset moving toward camera (z ranges from near to far)
        float z = fract(fi / float(GATES) - t * 0.12 * gateDensity);
        if (z < 0.01) continue;
        
        float dist = z * 8.0;
        float scale = 1.0 / (dist + 0.05);
        
        // Perspective coordinates
        vec2 p = uv * dist;
        
        // Twist through space
        float rotAngle = dist * twistAmount * 0.35 + sin(t * 0.5 + dist * 0.2) * 0.25;
        p = rot(rotAngle) * p;
        
        // Laser gate radius with beat pump
        float baseR = (1.1 + sin(fi * 0.8) * 0.15 + bassImpact * 0.2) * beamSpread;
        float d = abs(sdHexagon(p, baseR)) - 0.012;
        
        // Neon beam glow calculation
        float thick = 0.018 * (1.0 + bassImpact * 0.5);
        float beam = thick / (max(d, 0.0001) + thick);
        beam = pow(beam, 1.4);
        
        // Color alternating between primary & accent
        vec3 gateCol = mix(primaryColor.rgb, accentColor.rgb, 0.5 + 0.5 * sin(fi * 1.57 + t));
        
        // Depth fade-off
        float fade = smoothstep(8.0, 1.5, dist) * smoothstep(0.05, 0.4, dist);
        col += gateCol * beam * fade * glowIntensity;
    }
    
    // 6-way concert laser spotlights radiating from vortex core
    vec2 pCore = rot(t * 0.2) * uv;
    float angle = atan(pCore.y, pCore.x);
    float rays = cos(angle * 6.0 + sin(length(uv) * 4.0 - t * 2.0));
    rays = pow(clamp(rays * 0.5 + 0.5, 0.0, 1.0), 12.0);
    float rayFade = smoothstep(1.3, 0.05, length(uv)) * smoothstep(0.01, 0.15, length(uv));
    vec3 rayColor = mix(accentColor.rgb, primaryColor.rgb, clamp(length(uv) * 1.5, 0.0, 1.0));
    col += rayColor * rays * rayFade * (0.8 + bassImpact * 0.6) * glowIntensity;
    
    // Central high-energy convergence beacon
    float centerDist = length(uv);
    float beacon = 0.015 / (centerDist * centerDist + 0.008);
    col += vec3(0.9, 0.95, 1.0) * beacon * (0.25 + beat * 0.35);
    
    // Hue shift processing
    if (hueShift > 0.001) {
        vec3 hsv = rgb2hsv(col);
        hsv.x = fract(hsv.x + hueShift);
        col = hsv2rgb(hsv);
    }
    
    // Soft highlight compression & high impact tone
    col = col / (1.0 + col * 0.45);
    col = pow(col, vec3(0.92));
    
    gl_FragColor = vec4(col, 1.0);
}