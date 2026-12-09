/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Architectural Techno & Industrial Blast Gate VJ Layer",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "structureScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 5.0 },
    { "NAME": "laserBrightness", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.2, 1.0] }
  ]
}*/

#define PI 3.14159265359

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float box(vec3 p, vec3 b) {
    vec3 q = abs(p) - b;
    return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float map(vec3 p, float t, out float matId) {
    // Safety: keep camera ray path empty around origin (length(p.xy) < 0.9)
    float centerHole = length(p.xy) - 0.9;
    
    vec3 q = p;
    q.z = mod(q.z + t * 4.0, 4.0) - 2.0;
    
    // Heavy brutalist gate frames
    vec3 gateP = q;
    gateP.xy *= rot(floor(atan(gateP.y, gateP.x) / (PI / 2.0) + 0.5) * (PI / 2.0));
    float gates = box(gateP - vec3(1.6, 0.0, 0.0), vec3(0.4, 1.2, 0.3));
    
    // Sliding industrial interlocking teeth
    vec3 toothP = q;
    float phaseShift = pow(0.5 + 0.5 * cos(phase * 6.28318), 4.0) * 0.4;
    toothP.x = abs(toothP.x) - (1.1 + phaseShift + audioBass * 0.2);
    toothP.y = mod(toothP.y, 0.6) - 0.3;
    float teeth = box(toothP, vec3(0.5, 0.15, 0.15));
    
    // Sharp wireframe trusses
    vec3 trussP = q;
    trussP.xy = abs(trussP.xy) - vec3(1.3, 1.3);
    trussP.xy *= rot(PI * 0.25);
    float trusses = box(trussP, vec3(0.08, 0.8, 0.08));
    
    float dStruct = min(gates, min(teeth, trusses));
    dStruct = max(dStruct, -centerHole);
    
    // Edge laser rails
    float dLaser = length(abs(q.xy) - vec2(1.0, 1.0)) - 0.02;
    dLaser = max(dLaser, -centerHole);
    
    if (dLaser < dStruct) {
        matId = 1.0; // Laser
        return dLaser;
    } else {
        matId = 0.0; // Metal Structure
        return dStruct;
    }
}

vec3 calcNormal(vec3 p, float t) {
    float dummy;
    vec2 e = vec2(0.002, 0.0);
    return normalize(vec3(
        map(p + e.xyy, t, dummy) - map(p - e.xyy, t, dummy),
        map(p + e.yxy, t, dummy) - map(p - e.yxy, t, dummy),
        map(p + e.yyx, t, dummy) - map(p - e.yyx, t, dummy)
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed * 0.5;
    
    // Camera setup - ray origin safely outside or looking straight down clear path
    vec3 ro = vec3(0.0, 0.0, -3.0);
    vec3 rd = normalize(vec3(uv * (1.0 / structureScale), 1.0));
    
    float d = 0.0;
    float matId = 0.0;
    float hitMat = 0.0;
    vec3 p = ro;
    
    // Raymarching (safe <= 40 steps)
    for (int i = 0; i < 36; i++) {
        p = ro + rd * d;
        float dist = map(p, t, matId);
        if (abs(dist) < 0.003 || d > 12.0) {
            hitMat = matId;
            break;
        }
        d += dist * 0.7;
    }
    
    vec3 col = vec3(0.0);
    
    if (d < 12.0) {
        vec3 N = calcNormal(p, t);
        vec3 lightPos = vec3(sin(t * 2.0) * 2.0, cos(t * 1.5) * 2.0, p.z - 1.5);
        vec3 L = normalize(lightPos - p);
        vec3 V = -rd;
        vec3 H = normalize(L + V);
        
        // Dynamic hue shifted colors
        vec3 pCol = primaryColor.rgb;
        vec3 aCol = accentColor.rgb;
        if (hueShift > 0.001) {
            pCol = hsv2rgb(vec3(fract(hueShift), 0.8, 1.0));
            aCol = hsv2rgb(vec3(fract(hueShift + 0.35), 0.9, 1.0));
        }
        
        if (hitMat > 0.5) {
            // Vivid Laser lines
            col = mix(pCol, aCol, sin(p.z * 4.0 + t * 5.0) * 0.5 + 0.5) * 3.0 * laserBrightness;
            col += vec3(1.0) * pow(max(dot(V, N), 0.0), 4.0);
        } else {
            // Brutalist metallic lighting
            float diff = max(dot(N, L), 0.0);
            float spec = pow(max(dot(N, H), 0.0), 32.0) * 1.5; // Brushed-metal specular
            float rim = pow(1.0 - max(dot(V, N), 0.0), 3.0); // Sharp neon rim
            
            vec3 metalBase = vec3(0.08, 0.09, 0.11);
            col = metalBase * (diff + 0.1) + vec3(0.8, 0.9, 1.0) * spec;
            col += mix(pCol, aCol, sin(p.z * 2.0) * 0.5 + 0.5) * rim * (1.2 + audioHigh * 0.8);
        }
        
        // Fog attenuation to keep high contrast dark depth
        col *= exp(-0.25 * (d - 1.0));
    }
    
    // Edge laser ambient glow bloom
    float centerDist = length(uv);
    col += aCol * (0.015 / (abs(sin(uv.x * 10.0 + t) * uv.y) + 0.05)) * laserBrightness * (0.6 + audioMed * 0.4);
    
    // Tone mapping compression
    col = col / (1.0 + col * 0.5);
    
    // Layer 3 Alpha calculation (max channel, clean add/screen overlay)
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.4, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}