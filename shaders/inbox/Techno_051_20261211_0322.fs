/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "scale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0},
    {"NAME": "detail", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0},
    {"NAME": "laserColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.2, 1.0]},
    {"NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0},
    {"NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 1.5}
  ]
}*/
mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

float box(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy, RENDERSIZE.x);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(sin(t), cos(t)) * 0.1;
    
    vec2 p = uv * scale + tCircle;
    p *= rot(sin(t * 0.5) * 0.2);
    
    vec2 ip = floor(p);
    vec2 fp = fract(p) - 0.5;
    
    float gate = box(fp, vec2(0.35, 0.35 + sin(t + ip.x) * 0.1));
    float inner = box(fp, vec2(0.2, 0.2));
    
    float circuit = abs(fp.x * fp.y);
    float lines = smoothstep(0.01, 0.002, abs(circuit - 0.01));
    
    float structure = smoothstep(0.02, 0.0, abs(gate));
    float core = smoothstep(0.01, 0.0, abs(inner));
    
    vec3 metal = vec3(0.15, 0.18, 0.22) * (1.0 - length(uv));
    vec3 accent = laserColor.rgb * (lines * 2.0 + core * 3.0);
    
    vec3 col = metal + accent * glowIntensity;
    col += vec3(structure * 0.8);
    
    float centerMask = smoothstep(1.2, 0.3, length(uv));
    col *= centerMask;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
