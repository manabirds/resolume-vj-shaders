/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Heavy Architectural Techno Monoliths with Brushed Metal Specular and Rim Glow.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "structureScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "metalShininess", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define STEPS 36
#define FAR 20.0

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0/3.0, 1.0/3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

float sdBox(vec3 p, vec3 b) {
    vec3 q = abs(p) - b;
    return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float map(vec3 p, out float matID) {
    float t = TIME * speed * 0.5;
    mat2 rMat = rot(p.z * twist * 0.15 + t * 0.2);
    p.xy *= rMat;
    
    // Keep center tunnel clear for safety
    vec3 q = p;
    q.xy = mod(q.xy + 2.5, 5.0) - 2.5;
    q.z = mod(q.z + 2.0, 4.0) - 2.0;
    
    float size = 0.8 * structureScale;
    float dBox = sdBox(q, vec3(size, size * 1.5, size * 0.5));
    
    // Industrial grooves
    float dGrooves = max(dBox, -sdBox(q, vec3(size * 1.1, 0.08 * complexity, size * 0.6)));
    
    // Sliding blast gates / trusses along the sides
    vec3 q2 = p;
    q2.x = abs(q2.x) - 2.2;
    q2.z = mod(q2.z + t * 3.0, 6.0) - 3.0;
    float dTruss = sdBox(q2, vec3(0.3, 3.0, 0.8));
    
    float d = min(dGrooves, dTruss);
    matID = (d == dGrooves) ? 1.0 : 2.0;
    
    // Safe distance cut out around Z axis origin
    float safeZone = 1.2 - length(p.xy);
    return max(d, safeZone);
}

vec3 calcNormal(vec3 p) {
    float dummy;
    vec2 e = vec2(0.005, 0.0);
    return normalize(vec3(
        map(p + e.xyy, dummy) - map(p - e.xyy, dummy),
        map(p + e.yxy, dummy) - map(p - e.yxy, dummy),
        map(p + e.yyx, dummy) - map(p - e.yyx, dummy)
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    
    vec3 ro = vec3(0.0, 0.0, -4.0);
    vec3 rd = normalize(vec3(uv, 1.2));
    
    // Raymarch
    float dT = 0.0;
    float matID = 0.0;
    float hit = 0.0;
    for(int i = 0; i < STEPS; i++) {
        vec3 p = ro + rd * dT;
        float d = map(p, matID);
        if(d < 0.008) {
            hit = 1.0;
            break;
        }
        dT += d * 0.75;
        if(dT > FAR) break;
    }
    
    vec3 finalCol = vec3(0.01, 0.01, 0.02); // Deep dark background
    
    if(hit > 0.5) {
        vec3 p = ro + rd * dT;
        vec3 n = calcNormal(p);
        
        // Light setup
        float lAngle = lightAngle * 6.28318 + t * 0.5;
        vec3 lightPos = p + vec3(cos(lAngle) * 3.0, sin(lAngle) * 3.0, -2.0);
        vec3 lDir = normalize(lightPos - p);
        vec3 viewDir = normalize(-rd);
        
        // Diffuse & Brushed Metal Specular
        float diff = max(dot(n, lDir), 0.0);
        vec3 halfDir = normalize(lDir + viewDir);
        float spec = pow(max(dot(n, halfDir), 0.0), 32.0 * metalShininess);
        
        // Sharp Rim Lighting (Laser Red / Electric Cyan accents)
        float rim = pow(1.0 - max(dot(n, viewDir), 0.0), 3.0);
        vec3 accentBase = mix(vec3(1.0, 0.05, 0.2), vec3(0.0, 0.8, 1.0), step(0.5, fract(hueShift + p.z * 0.1)));
        vec3 accentCol = hsv2rgb(vec3(hueShift + (matID * 0.3), 0.9, 1.0));
        
        // Metallic Gunmetal Base
        vec3 metal = vec3(0.15, 0.17, 0.2) * diff + vec3(0.8) * spec * metalShininess;
        
        finalCol = metal + accentCol * rim * laserGlow * 1.5;
        
        // Depth Fog
        float fog = exp(-dT * 0.15);
        finalCol = mix(vec3(0.01, 0.01, 0.03), finalCol, fog);
    }
    
    // Volumetric Glow overlay
    float centerGlow = 0.05 / (length(uv) + 0.2);
    vec3 glowCol = hsv2rgb(vec3(hueShift, 0.8, 1.0)) * centerGlow * laserGlow;
    finalCol += glowCol;
    
    // Tone mapping & contrast
    finalCol = smoothstep(0.0, 1.0, finalCol);
    finalCol = pow(finalCol, vec3(0.9));
    
    gl_FragColor = vec4(finalCol, 1.0);
}