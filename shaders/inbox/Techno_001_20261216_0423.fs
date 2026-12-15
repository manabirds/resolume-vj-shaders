/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "structureScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "lightAngle", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float map(vec3 p, float t, float beat) {
    vec3 q = p;
    q.z = mod(q.z + t * 4.0, 4.0) - 2.0;
    
    vec2 id = floor(q.xy * structureScale);
    vec2 f = fract(q.xy * structureScale) - 0.5;
    
    float box = max(abs(f.x) - 0.4, max(abs(f.y) - 0.4, abs(q.z) - 0.8));
    float gate = abs(q.x) - (0.8 + 0.2 * sin(t + q.z + beat * 0.5));
    return max(box, -gate);
}

vec3 getNormal(vec3 p, float t, float beat) {
    vec2 e = vec2(0.005, 0.0);
    return normalize(vec3(
        map(p + e.xyy, t, beat) - map(p - e.xyy, t, beat),
        map(p + e.yxy, t, beat) - map(p - e.yxy, t, beat),
        map(p + e.yyx, t, beat) - map(p - e.yyx, t, beat)
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (1.0 + audioBass);
    
    vec3 ro = vec3(0.0, 0.0, -3.0);
    vec3 rd = normalize(vec3(uv, 1.2));
    
    float d = 0.0;
    float tMax = 20.0;
    for(int i = 0; i < 32; i++) {
        vec3 pos = ro + rd * d;
        float h = map(pos, t, beat);
        if(h < 0.005 || d > tMax) break;
        d += h;
    }
    
    vec3 col = vec3(0.02);
    if(d < tMax) {
        vec3 pos = ro + rd * d;
        vec3 N = getNormal(pos, t, beat);
        
        float lAng = (lightAngle + t / 6.2831853) * 6.2831853;
        vec3 lightPos = vec3(cos(lAng) * 3.0, sin(lAng) * 3.0, pos.z - 1.0);
        vec3 L = normalize(lightPos - pos);
        
        float diff = max(0.0, dot(N, L));
        float spec = pow(max(0.0, dot(reflect(-L, N), -rd)), 32.0);
        float rim = pow(1.0 - max(0.0, dot(-rd, N)), 4.0);
        
        vec3 metal = vec3(0.4, 0.43, 0.48) * diff;
        vec3 laser = hsv2rgb(vec3(hueShift, 0.8, 1.0)) * laserColor.rgb;
        
        col = metal + vec3(0.9) * spec + laser * rim * 1.5;
        float fog = exp(-d * 0.12);
        col = mix(vec3(0.01, 0.02, 0.04), col, fog);
    }
    
    col *= glowIntensity;
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
