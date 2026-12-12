/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "coreRadius", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 },
    { "NAME": "gearTeeth", "TYPE": "float", "DEFAULT": 16.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "metallicSpec", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "plasmaColor", "TYPE": "color", "DEFAULT": [0.0, 0.85, 1.0, 1.0] }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(loopT), sin(loopT));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
    
    vec2 p = uv / coreRadius;
    float r = length(p);
    float a = atan(p.y, p.x);
    
    // Multi-ring mechanical gears
    float gear1 = sin(a * gearTeeth + loopT * 2.0) * 0.04;
    float ring1 = abs(r - 0.75 + gear1) - 0.03;
    
    float gear2 = sin(a * (gearTeeth * 0.75) - loopT * 2.0) * 0.035;
    float ring2 = abs(r - 0.55 + gear2) - 0.025;
    
    float turbine = sin(a * 8.0 + r * 10.0 + loopT * 3.0) * 0.05;
    float ring3 = abs(r - 0.35 + turbine) - 0.02;
    
    float dMech = min(ring1, min(ring2, ring3));
    
    // 2.5D SDF Normal Generation
    float eps = 0.005;
    float dX = (abs(length(p + vec2(eps, 0.0)) - 0.75) - abs(length(p - vec2(eps, 0.0)) - 0.75)) / (2.0 * eps);
    float dY = (abs(length(p + vec2(0.0, eps)) - 0.75) - abs(length(p - vec2(0.0, eps)) - 0.75)) / (2.0 * eps);
    vec3 N = normalize(vec3(dX, dY, 0.3));
    
    // Orbiting 3D Point Light
    vec3 L = normalize(vec3(tCircle.x * 0.8, tCircle.y * 0.8, 0.9));
    vec3 V = vec3(0.0, 0.0, 1.0);
    vec3 H = normalize(L + V);
    
    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(N, H), 0.0), 24.0) * metallicSpec;
    
    vec3 metalCol = vec3(0.12, 0.15, 0.18) + vec3(0.6, 0.7, 0.8) * diff * 0.5 + vec3(1.0) * spec;
    float mechMask = smoothstep(0.015, 0.0, dMech);
    
    // Central Pulsing Plasma Core
    float coreGlow = 0.03 / (r * r + 0.04) * glowIntensity * (1.0 + beat * 1.5);
    float plasmaRings = sin(r * 30.0 - loopT * 6.0) * 0.5 + 0.5;
    
    vec3 col = metalCol * mechMask;
    col += plasmaColor.rgb * (coreGlow * plasmaRings + (0.01 / (abs(dMech) + 0.02)) * 0.4);
    
    // Sweeping laser reticle
    float sweep = smoothstep(0.99, 1.0, cos(a - loopT * 2.0));
    col += vec3(1.0, 0.2, 0.3) * sweep * smoothstep(0.9, 0.2, r) * 1.2;
    
    if (hueShift > 0.001) {
        float ang = hueShift * 6.2831853;
        mat3 rot = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
                   mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) * cos(ang) +
                   mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203) * sin(ang);
        col = clamp(rot * col, 0.0, 2.0);
    }
    
    gl_FragColor = vec4(col, 1.0);
}
