/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "High-speed EDM Festival Neon Gate Tunnel & Laser Fans",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gateDensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "laserSpread", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "twistAmount", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "cyanColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "magentaColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.65, 1.0] }
  ]
}*/

vec2 rot(vec2 p, float a) {
    float c = cos(a), s = sin(a);
    return vec2(p.x * c - p.y * s, p.x * s + p.y * c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float hexDist(vec2 p) {
    p = abs(p);
    return max(p.x * 0.8660254 + p.y * 0.5, p.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    
    // Beat pulse & audio reactivity
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0);
    float bassMod = 1.0 + audioBass * 0.4 + beat * 0.25;
    float t = TIME * speed * 2.0;
    
    vec3 col = vec3(0.0);
    
    // 1. Ray-like Concert Lasers (V-shape / Fans from bottom center and sides)
    vec2 luv = uv;
    luv.x = abs(luv.x);
    float fanAngle = atan(luv.x, luv.y + 0.8);
    float laserBeams = sin(fanAngle * 18.0 * laserSpread - t * 1.5);
    laserBeams = smoothstep(0.85, 0.98, laserBeams);
    float laserFade = exp(-length(luv - vec2(0.0, -0.6)) * 1.2);
    vec3 laserCol = mix(cyanColor.rgb, magentaColor.rgb, sin(fanAngle * 4.0 + t) * 0.5 + 0.5);
    col += laserCol * laserBeams * laserFade * 1.6 * bassMod;

    // 2. High-speed 3D Hex Gate Perspective Tunnel
    float pDist = max(abs(uv.x), abs(uv.y));
    if (pDist > 0.001) {
        for (int i = 1; i <= 14; i++) {
            float fi = float(i);
            // Depth planes moving towards camera
            float z = fract(fi * 0.0714 - t * 0.35 * gateDensity);
            float depth = z * 8.0 + 0.05;
            float pScale = 1.0 / depth;
            
            vec2 p = uv * depth;
            // Mirrored twist along depth
            p = rot(p, (depth * 0.3 + t * 0.2) * twistAmount);
            p.x = abs(p.x);
            
            // Hexagonal frame SDF
            float r = hexDist(p);
            float targetR = 1.6 * bassMod;
            float edge = abs(r - targetR);
            
            // Gate thickness & sharp core + volumetric outer bloom
            float core = 0.015 / (edge * edge + 0.003);
            float glow = 0.05 / (edge + 0.06);
            
            // Color alternation & distance falloff
            float blendMix = fract(fi * 0.3 + depth * 0.15);
            vec3 gateCol = mix(cyanColor.rgb, magentaColor.rgb, blendMix);
            gateCol += vec3(0.3, 0.6, 1.0) * (audioHigh * 0.5);
            
            float zFade = smoothstep(0.0, 1.5, depth) * smoothstep(8.5, 3.5, depth);
            col += gateCol * (core * 0.4 + glow * glowIntensity) * zFade;
        }
    }
    
    // Central Core Portal Glow
    float centerDist = length(uv);
    float corePulse = (0.04 / (centerDist + 0.08)) * (0.8 + beat * 0.6);
    col += mix(magentaColor.rgb, cyanColor.rgb, 0.5) * corePulse * glowIntensity;
    
    // Hue shift adjustment
    if (hueShift > 0.001) {
        // RGB to simple hue rotation
        vec3 hsv = vec3(0.0);
        // approximate by lerping
        col = rot(col.xy, hueShift * 6.2831853).xyx * 0.5 + col * 0.5;
        col = max(col, vec3(0.0));
    }
    
    // Soft highlight compression & dark background protection
    col = col / (1.0 + col * 0.25);
    col = clamp(col, 0.0, 1.0);
    
    gl_FragColor = vec4(col, 1.0);
}