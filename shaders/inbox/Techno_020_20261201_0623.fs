/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Brutalist Hydraulic Grid Layer 2 Background",
  "CREDITS": "VJ Shader",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 6.0 },
    { "NAME": "hydraulicDepth", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "accentLevel", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define MAX_STEPS 64
#define SURF_DIST 0.005
#define MAX_DIST 20.0

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdBox(vec3 p, vec3 b) {
    vec3 q = abs(p) - b;
    return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float map(vec3 p) {
    float t = TIME * speed;
    vec3 id = floor((p + gridScale*0.5) / gridScale);
    vec3 q = mod(p + gridScale*0.5, gridScale) - gridScale*0.5;
    
    float hydraulic = sin(t * 1.5 + id.x * 0.5 + id.z * 0.3) * hydraulicDepth * 0.8;
    q.y -= hydraulic;
    
    float block = sdBox(q, vec3(0.9, 1.2 + hydraulic*0.5, 0.9));
    float frame = sdBox(q, vec3(1.0, 0.1, 1.0));
    
    return min(block, frame);
}

vec3 calcNormal(vec3 p) {
    float d = map(p);
    vec2 e = vec2(0.002, 0.0);
    vec3 n = d - vec3(map(p - e.xyy), map(p - e.yxy), map(p - e.yyx));
    return normalize(n);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed * 0.2;
    
    vec3 ro = vec3(sin(t) * 4.0, 3.0, cos(t) * 4.0);
    vec3 ta = vec3(0.0, 0.0, 0.0);
    vec3 ww = normalize(ta - ro);
    vec3 uu = normalize(cross(ww, vec3(0.0, 1.0, 0.0)));
    vec3 vv = normalize(cross(uu, ww));
    vec3 rd = normalize(uv.x * uu + uv.y * vv + 1.2 * ww);
    
    float dO = 0.0;
    float dS = 0.0;
    for(int i = 0; i < MAX_STEPS; i++) {
        vec3 p = ro + rd * dO;
        dS = map(p);
        dO += dS;
        if(dS < SURF_DIST || dO > MAX_DIST) break;
    }
    
    vec3 col = vec3(0.02); // Deep dark background
    
    if(dO < MAX_DIST) {
        vec3 p = ro + rd * dO;
        vec3 n = calcNormal(p);
        
        // Stark directional industrial lighting
        vec3 lightDir = normalize(vec3(0.5, 1.0, -0.8));
        float diff = max(dot(n, lightDir), 0.0);
        float ambient = 0.08;
        
        // Harsh shadow / edge feel
        diff = pow(diff, contrast);
        float spec = pow(max(dot(reflect(-lightDir, n), -rd), 0.0), 16.0);
        
        // Base monochrome brutalist tone
        float baseLuma = clamp(diff + ambient + spec * 0.5, 0.0, 1.0);
        vec3 mono = vec3(baseLuma);
        
        // Industrial accent highlights based on height and hueShift
        vec3 accentCol = hsv2rgb(vec3(hueShift, 0.7, 1.0));
        float accentMask = smoothstep(0.4, 0.9, sin(p.y * 2.0 + TIME * speed));
        
        col = mix(mono, accentCol * baseLuma, accentMask * accentLevel);
        
        // Distance fog for atmospheric depth
        float fog = smoothstep(MAX_DIST * 0.2, MAX_DIST, dO);
        col = mix(col, vec3(0.02), fog);
    }
    
    // Soft highlight compression
    col = col / (1.0 + col * 0.2);
    
    gl_FragColor = vec4(col, 1.0);
}