/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Industrial Brutalist Hydraulic Grid Raymarcher",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "extrudeDepth", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "edgeBrightness", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }
  ]
}*/

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

float map(vec3 p) {
    vec3 q = p;
    q.xy *= rot(p.z * 0.1);
    vec2 gridParams = floor(q.xy * gridDensity);
    float t = TIME * speed * 2.0;
    float phase = sin(gridParams.x * 3.0 + gridParams.y * 5.0 + t);
    float h = clamp(phase * extrudeDepth, -1.0, 1.0);
    
    vec2 r = fract(q.xy * gridDensity) - 0.5;
    float dBox = max(abs(r.x), abs(r.y)) - 0.42;
    float dZ = abs(q.z - h) - 0.2;
    float block = max(dBox, dZ);
    
    float frame = max(abs(r.x), abs(r.y)) - 0.46;
    frame = max(frame, abs(q.z) - 3.0);
    
    return min(block, frame);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 ro = vec3(0.0, 0.0, -4.0);
    vec3 rd = normalize(vec3(st, 1.0));
    
    float t = 0.0;
    float d = 0.0;
    float edge = 0.0;
    
    for(int i = 0; i < 48; i++) {
        vec3 p = ro + rd * t;
        d = map(p);
        if(abs(d) < 0.002 || t > 10.0) break;
        t += d * 0.5;
        edge += 0.02 / (abs(d) + 0.01);
    }
    
    vec3 col = vec3(0.0);
    if(t < 10.0) {
        vec3 p = ro + rd * t;
        vec2 eps = vec2(0.005, 0.0);
        vec3 n = normalize(vec3(
            map(p + eps.xyy) - map(p - eps.xyy),
            map(p + eps.yxy) - map(p - eps.yxy),
            map(p + eps.yyx) - map(p - eps.yyx)
        ));
        
        float diff = max(dot(n, normalize(vec3(0.5, 1.0, -1.0))), 0.0);
        float spec = pow(max(dot(reflect(rd, n), normalize(vec3(0.5, 1.0, -1.0))), 0.0), 16.0);
        
        col = vec3(diff * 0.8 + spec * 0.5);
        col *= smoothstep(8.0, 2.0, t);
    }
    
    col += vec3(edge * 0.015 * edgeBrightness);
    col += vec3(glowIntensity * 0.15 / (t * t + 0.5));
    
    col = pow(col, vec3(contrast));
    
    if(hueShift > 0.01) {
        vec3 tint = hsv2rgb(vec3(hueShift, 0.7, 1.0));
        col = mix(col, col * tint, 0.85);
    }
    
    col = clamp(col, 0.0, 1.0);
    float alpha = max(col.r, max(col.g, col.b));
    
    gl_FragColor = vec4(col, alpha);
}