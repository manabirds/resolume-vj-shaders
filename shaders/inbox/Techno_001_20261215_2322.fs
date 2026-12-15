/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.1, 1.0] }
  ]
}*/
float sdBox(vec3 p, vec3 b) {
    vec3 q = abs(p) - b;
    return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float map(vec3 p, float t) {
    vec3 q = p;
    q.z = mod(q.z + t * 4.0, 4.0) - 2.0;
    float gateShift = sin(t + floor(p.z / 4.0)) * 0.8;
    vec3 q1 = q;
    q1.x = abs(q1.x) - 1.8 - gateShift;
    float monolith = sdBox(q1, vec3(0.4, 2.5, 0.8));
    float hollow = length(p.xy) - 1.2;
    return max(monolith, -hollow);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    
    vec3 ro = vec3(0.0, 0.0, -3.0);
    vec3 rd = normalize(vec3(uv, 1.2));
    
    float d = 0.0;
    float tMat = 0.0;
    for(int i = 0; i < 35; i++) {
        vec3 p = ro + rd * d;
        float h = map(p, t);
        if(abs(h) < 0.002 || d > 20.0) break;
        d += h;
    }
    
    vec3 col = vec3(0.02);
    if(d < 20.0) {
        vec3 p = ro + rd * d;
        vec2 e = vec2(0.005, 0.0);
        vec3 n = normalize(vec3(map(p+e.xyy,t)-map(p-e.xyy,t), map(p+e.yxy,t)-map(p-e.yxy,t), map(p+e.yyx,t)-map(p-e.yyx,t)));
        vec3 lightPos = vec3(sin(t)*2.0, 2.0, p.z - 1.0);
        vec3 l = normalize(lightPos - p);
        float diff = max(dot(n, l), 0.0);
        float spec = pow(max(dot(reflect(-l, n), -rd), 0.0), 16.0);
        float fresnel = pow(1.0 - max(dot(-rd, n), 0.0), 3.0);
        
        vec3 metal = vec3(0.2, 0.22, 0.25) * (diff + 0.1) + vec3(0.6) * spec;
        vec3 accent = laserColor.rgb * fresnel * 2.0;
        col = metal + accent;
    }
    
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) + audioBass * 0.5;
    float beam = smoothstep(0.03, 0.0, abs(uv.y)) * step(1.0, length(uv.x));
    col += laserColor.rgb * beam * (1.5 + beat) * glowIntensity;
    
    gl_FragColor = vec4(col, 1.0);
}
