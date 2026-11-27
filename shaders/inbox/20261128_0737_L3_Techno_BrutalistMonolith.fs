/*{
  "DESCRIPTION": "Stark brutalist monolith grid with dynamic industrial light strips for Techno Layer 3 overlays.",
  "CREDIT": "VJ Shader Specialist",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "strobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define MAX_STEPS 64
#define SURF_DIST 0.003
#define MAX_DIST 18.0

vec3 hueToRGB(float h) {
    vec3 c = clamp(abs(mod(h * 6.0 + vec3(0.0, 4.0, 2.0), 6.0) - 3.0) - 1.0, 0.0, 1.0);
    return c * c * (3.0 - 2.0 * c);
}

mat2 rot2D(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

float sdBox(vec3 p, vec3 b) {
    vec3 q = abs(p) - b;
    return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

vec2 map(vec3 p) {
    vec3 q = p;
    float scale = max(0.4, gridScale * 2.0);
    q.xz = mod(q.xz + scale * 0.5, scale) - scale * 0.5;
    
    vec2 id = floor((p.xz + scale * 0.5) / scale);
    float hVar = sin(id.x * 1.5 + id.y * 2.3 + TIME * speed * 2.0) * pulse * 1.2 * complexity;
    
    float box = sdBox(q, vec3(0.35 * scale, 1.8 + hVar, 0.35 * scale));
    
    float glow = smoothstep(0.08, 0.0, abs(q.y - sin(TIME * speed * 2.5 + id.x * 0.7) * 1.5));
    glow *= (1.0 - smoothstep(0.3 * scale, 0.35 * scale, max(abs(q.x), abs(q.z))));
    
    return vec2(box, glow);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed * 0.4;
    
    vec3 ro = vec3(sin(t * 0.3) * 4.0, 3.5 + sin(t * 0.2) * 1.2, t * 5.0);
    vec3 ta = vec3(0.0, -0.5, ro.z + 5.0);
    
    vec3 ww = normalize(ta - ro);
    vec3 uu = normalize(cross(ww, vec3(0.0, 1.0, 0.0)));
    vec3 vv = normalize(cross(uu, ww));
    vec3 rd = normalize(uv.x * uu + uv.y * vv + 1.1 * ww);
    
    rd.xy *= rot2D(sin(t * 0.15) * 0.1);

    float dO = 0.0;
    float totalEmissive = 0.0;
    
    for(int i = 0; i < MAX_STEPS; i++) {
        vec3 p = ro + rd * dO;
        vec2 res = map(p);
        totalEmissive += res.y * 0.035 * (1.0 - dO / MAX_DIST);
        dO += res.x * 0.65;
        if(res.x < SURF_DIST || dO > MAX_DIST) break;
    }
    
    vec3 col = vec3(0.0);
    if(dO < MAX_DIST) {
        vec3 p = ro + rd * dO;
        vec3 eps = vec3(0.005, 0.0, 0.0);
        vec3 n = normalize(vec3(
            map(p + eps.xyy).x - map(p - eps.xyy).x,
            map(p + eps.yxy).x - map(p - eps.yxy).x,
            map(p + eps.yyx).x - map(p - eps.yyx).x
        ));
        
        vec3 lightDir = normalize(vec3(0.6, 1.2, -0.4));
        float diff = max(dot(n, lightDir), 0.0);
        float spec = pow(max(dot(reflect(-lightDir, n), -rd), 0.0), 32.0);
        
        vec3 baseCol = vec3(diff * 0.5 + 0.05) + vec3(spec * 0.6);
        float fade = smoothstep(MAX_DIST, 3.0, dO);
        col = baseCol * fade;
    }
    
    vec3 accentColor = hueToRGB(hueShift);
    col += accentColor * totalEmissive * accentGlow * 3.5;
    
    if(strobe > 0.001) {
        float s = sin(TIME * 25.0) * 0.5 + 0.5;
        col *= mix(1.0, s, strobe * 0.85);
    }
    
    float luma = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    gl_FragColor = vec4(col, luma);
}