/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "structureScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "metallic", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.2, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float map(vec3 p) {
    p.xy *= structureScale;
    vec3 q = mod(p, 2.0) - 1.0;
    float box = max(abs(q.x) - 0.4, max(abs(q.y) - 0.4, abs(q.z) - 0.6));
    float pillar = length(q.xy) - 0.2;
    return max(box, -pillar);
}

vec3 getNormal(vec3 p) {
    vec2 e = vec2(0.001, 0.0);
    return normalize(vec3(
        map(p + e.xyy) - map(p - e.xyy),
        map(p + e.yxy) - map(p - e.yxy),
        map(p + e.yyx) - map(p - e.yyx)
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float beatPulse = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * audioBass;
    
    vec3 ro = vec3(0.0, 0.0, loopT * 0.3183);
    vec3 rd = normalize(vec3(uv, 1.0));
    
    float d = 0.0;
    float t = 0.0;
    for(int i = 0; i < 32; i++) {
        vec3 p = ro + rd * t;
        float safeDist = map(p);
        if(length(p.xy) < 0.6) safeDist = max(safeDist, 0.6 - length(p.xy));
        d = safeDist;
        t += d;
        if(d < 0.005 || t > 20.0) break;
    }
    
    vec3 col = vec3(0.02);
    if(t < 20.0) {
        vec3 p = ro + rd * t;
        vec3 n = getNormal(p);
        vec3 lightPos = vec3(cos(loopT), sin(loopT), p.z + 1.0);
        vec3 l = normalize(lightPos - p);
        
        float diff = max(dot(n, l), 0.0);
        float spec = pow(max(dot(reflect(-l, n), -rd), 0.0), 32.0) * metallic;
        float rim = pow(1.0 - max(dot(-rd, n), 0.0), 4.0);
        
        vec3 baseColor = mix(vec3(0.15, 0.17, 0.2), accentColor.rgb, hueShift);
        col = baseColor * diff + vec3(spec) + accentColor.rgb * rim * laserGlow;
        col *= 1.0 + beatPulse * 0.5;
    }
    
    col += accentColor.rgb * laserGlow * 0.05 / (abs(uv.y) + 0.05);
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
