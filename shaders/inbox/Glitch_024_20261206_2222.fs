/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "splitAmount", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.1 }, { "NAME": "sliceDispl", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "glowInt", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float noise(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
    vec2 uv = gl_FragCoord.xy / RENDERSIZE.xy;
    vec2 p = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = TIME * speed * 1.5;
    
    // Horizontal slice displacement
    float slice = step(0.95, fract(p.y * 10.0 + t)) * (noise(vec2(t, floor(p.y * 20.0))) - 0.5) * sliceDispl * 0.2;
    p.x += slice;
    
    // Twist
    float r = length(p);
    float a = atan(p.y, p.x) + r * twist;
    vec2 tp = vec2(cos(a), sin(a)) * r;
    
    // Data-stream lines
    float streams = 0.0;
    for(float i = 1.0; i <= 4.0; i++) {
        float freq = density * i;
        float st = t * (i * 0.5 + 0.5);
        float beam = smoothstep(0.03, 0.0, abs(fract(tp.y * freq + st) - 0.5) - 0.4);
        float dat = step(0.8, noise(vec2(floor(tp.y * freq + st), i * 12.3 + floor(tp.x * 5.0))));
        streams += beam * dat / i;
    }
    
    // Wave distortion
    float wave = sin(tp.x * 10.0 + t * 3.0) * cos(tp.y * 10.0 - t * 2.0);
    
    // RGB Chromatic Split
    vec2 dir = normalize(p + 0.001);
    vec3 col = vec3(0.0);
    
    float rChan = smoothstep(0.4, 0.0, abs(r + wave * 0.1 - 0.5 + splitAmount));
    float gChan = smoothstep(0.4, 0.0, abs(r + wave * 0.1 - 0.5));
    float bChan = smoothstep(0.4, 0.0, abs(r + wave * 0.1 - 0.5 - splitAmount));
    
    vec3 baseColor = hsv2rgb(vec3(hueShift + t * 0.05, 0.8, 1.0));
    
    col.r = rChan * streams * baseColor.r * 2.0;
    col.g = gChan * streams * baseColor.g * 2.0;
    col.b = bChan * streams * baseColor.b * 2.0;
    
    col *= glowInt;
    
    // Pure black background
    col = clamp(col, 0.0, 1.0);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}