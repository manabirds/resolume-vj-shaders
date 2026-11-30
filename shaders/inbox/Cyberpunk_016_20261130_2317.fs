/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "scanRate", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= zoom;
    float t = TIME * speed;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    vec3 col = vec3(0.0);
    
    // Radar sweep
    float sweepAngle = mod(t * scanRate, 6.28318);
    float diffAngle = mod(a - sweepAngle, 6.28318);
    float sweep = smoothstep(6.28, 6.27, diffAngle) * 0.8;
    
    // Concentric rings
    float grid = abs(sin(r * 20.0 - t * 2.0));
    grid = smoothstep(0.9, 1.0, grid) * (1.0 - smoothstep(0.0, 0.8, r));
    
    // Target lock reticle
    float reticle = abs(r - 0.4);
    reticle = smoothstep(0.02, 0.0, reticle);
    
    float box = max(abs(uv.x), abs(uv.y));
    float hudBox = smoothstep(0.005, 0.0, abs(box - 0.6)) * step(box, 0.6);
    
    float pattern = sweep + grid * 0.5 + reticle + hudBox;
    
    vec3 baseCol = hsv2rgb(vec3(fract(hueShift + r * 0.2 + t * 0.05), 0.8, 0.9));
    col += baseCol * pattern * glowIntensity;
    
    // Vignette & dark background constraint
    col *= smoothstep(0.9, 0.2, r);
    
    gl_FragColor = vec4(col, clamp(dot(col, vec3(0.299, 0.587, 0.114)), 0.0, 1.0));
}