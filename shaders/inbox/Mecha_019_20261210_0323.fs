/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "coreSize", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "gearDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "specularPower", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "secondaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.0, 1.0] }
  ]
}*/

#define PI 3.14159265359

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float map(vec3 p) {
    p.xy *= rot(TIME * speed * 0.1);
    float r = length(p.xy);
    float a = atan(p.y, p.x);
    
    // Base reactor shape
    float d = length(p) - (1.2 * coreSize);
    
    // Interlocking gear rings
    float ring1 = abs(r - 1.8 * coreSize) - 0.08;
    ring1 = max(ring1, abs(p.z) - 0.1);
    float teeth1 = sin(a * gearDensity + TIME * speed * 2.0) * 0.05;
    ring1 -= teeth1;
    
    float ring2 = abs(r - 2.4 * coreSize) - 0.06;
    ring2 = max(ring2, abs(p.z) - 0.05);
    float teeth2 = cos(a * (gearDensity * 1.5) - TIME * speed * 1.5) * 0.04;
    ring2 -= teeth2;
    
    // Central plasma sphere cut
    float core = length(p) - (0.8 * coreSize);
    
    return min(min(d, ring1), min(ring2, core));
}

vec3 getNormal(vec3 p) {
    vec2 e = vec2(0.005, 0.0);
    return normalize(vec3(
        map(p + e.xyy) - map(p - e.xyy),
        map(p + e.yxy) - map(p - e.yxy),
        map(p + e.yyx) - map(p - e.yyx)
    ));
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    float bPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * 0.3 + (audioBass * 0.4);
    
    // Camera orbiting at safe radius
    vec3 ro = vec3(sin(t * 0.3) * 5.0, cos(t * 0.2) * 2.0, cos(t * 0.3) * 5.0);
    vec3 ta = vec3(0.0);
    vec3 ww = normalize(ta - ro);
    vec3 uu = normalize(cross(ww, vec3(0.0, 1.0, 0.0)));
    vec3 vv = normalize(cross(uu, ww));
    vec3 rd = normalize(st.x * uu + st.y * vv + 1.5 * ww);
    
    // Raymarch loop
    float d = 0.0;
    float tMax = 12.0;
    for(int i = 0; i < 36; i++) {
        float h = map(ro + rd * d);
        if(h < 0.002 || d > tMax) break;
        d += h;
    }
    
    vec3 col = vec3(0.01, 0.01, 0.02); // Dark background
    
    if(d < tMax) {
        vec3 p = ro + rd * d;
        vec3 n = getNormal(p);
        vec3 lightPos = vec3(sin(t * 2.0) * 3.0, 2.0, cos(t * 2.0) * 3.0);
        vec3 l = normalize(lightPos - p);
        vec3 v = normalize(ro - p);
        vec3 h = normalize(l + v);
        
        // Lighting calculation
        float diff = max(dot(n, l), 0.0);
        float spec = pow(max(dot(n, h), 0.0), specularPower);
        float rim = pow(1.0 - max(dot(v, n), 0.0), 3.0);
        
        // Metallic dynamic coloring
        vec3 baseCol = mix(primaryColor.rgb, secondaryColor.rgb, sin(length(p.xy) * 2.0 + t) * 0.5 + 0.5);
        baseCol = hsv2rgb(vec3(fract(hueShift + length(p) * 0.1), 0.8, 1.0));
        
        col = baseCol * (diff * 0.6 + 0.2) + vec3(1.0) * spec * 0.8 + baseCol * rim * 1.5;
    }
    
    // 2.5D Sweeping HUD Reticle Overlay
    float r = length(st);
    float a = atan(st.y, st.x);
    float reticle = smoothstep(0.005, 0.0, abs(r - 0.45)) * 0.5;
    reticle += smoothstep(0.008, 0.0, abs(sin(a * 4.0 + t * 2.0))) * step(0.4, r) * step(r, 0.5);
    float centerLaser = smoothstep(0.015, 0.0, length(st) - (0.05 + bPulse * 0.05));
    
    vec3 hudCol = mix(secondaryColor.rgb, vec3(1.0, 0.9, 0.3), bPulse);
    col += (hudCol * reticle + vec3(1.0, 0.2, 0.1) * centerLaser * 2.0) * glowIntensity;
    
    // Energy Glow & Compression
    col += primaryColor.rgb * (bPulse * 0.5) * (glowIntensity / (d * 0.5 + 0.5));
    col = (1.0 - exp(-col * 1.3)); // Tone mapping
    
    gl_FragColor = vec4(col, 1.0);
}