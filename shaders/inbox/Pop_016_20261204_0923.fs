/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scaleSize", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "glowInt", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": -1.0, "MAX": 1.0 } ] }*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sbox(vec2 p, vec2 b, float r) {
    return length(max(abs(p) - b + r, 0.0)) - r;
}

float sdHeart(vec2 p) {
    p.y -= 0.2;
    float outer = length(p);
    p.x = abs(p.x);
    float d = length(p - vec2(0.2, 0.2));
    if (p.x + p.y > 0.6) d = length(p - vec2(0.3, 0.3));
    return length(p - vec2(0.0, 0.5)) * 0.5 - 0.25;
}

float sdStar5(vec2 p, float r, float rf) {
    const vec2 k1 = vec2(0.809016994375, -0.587785252292);
    const vec2 k2 = vec2(-0.309016994375, -0.951056516295);
    p.x = abs(p.x);
    p -= 2.0 * max(dot(k1, p), 0.0) * k1;
    p -= 2.0 * max(dot(k2, p), 0.0) * k2;
    p.x = abs(p.x);
    p.y -= r;
    vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0, 1);
    float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
    return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scaleSize;
    
    float t = TIME * speed * 1.5;
    
    // Background
    vec3 col = vec3(0.02, 0.01, 0.05);
    
    // Rainbow Waves
    float wave = sin(uv.x * 4.0 + t + sin(uv.y * 3.0 + t * 0.5)) * 0.5 + 0.5;
    vec3 waveCol = hsv2rgb(vec3(uv.x * 0.2 + t * 0.1 + hueShift, 0.8, 0.9));
    col += waveCol * wave * 0.2;
    
    // Objects grid / loop
    for(int i=0; i<5; i++) {
        float fi = float(i);
        vec2 p = uv;
        
        // Motion
        float offsetT = t * (0.5 + fi * 0.1);
        p.x += sin(offsetT + fi * 2.0) * 0.4;
        p.y += cos(offsetT * 0.7 + fi * 1.5) * 0.3;
        
        // Twist
        float angle = offsetT * twist;
        mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
        p *= rot;
        
        float d = 1.0;
        vec3 objCol = vec3(1.0);
        
        if (i == 0) {
            d = sdHeart(p * 2.0) * 0.5;
            objCol = hsv2rgb(vec3(0.95 + hueShift, 0.9, 1.0));
        } else if (i == 1) {
            d = sdStar5(p * 1.5, 0.3, 0.5);
            objCol = hsv2rgb(vec3(0.15 + hueShift, 0.8, 1.0));
        } else if (i == 2) {
            d = length(p) - 0.25;
            objCol = hsv2rgb(vec3(0.55 + hueShift, 0.9, 1.0));
        } else if (i == 3) {
            d = sbox(p, vec2(0.2), 0.08);
            objCol = hsv2rgb(vec3(0.3 + hueShift, 0.9, 1.0));
        } else {
            d = sdStar5(p * 2.0, 0.2, 0.4);
            objCol = hsv2rgb(vec3(0.75 + hueShift, 0.9, 1.0));
        }
        
        // SDF Shading & Glossy 2.5D Rim
        float smoothD = smoothstep(0.02, 0.0, d);
        float rim = smoothstep(0.0, 0.05, abs(d)) * glowInt;
        
        vec3 finalObj = objCol * (smoothD + (1.0 - rim) * 0.5);
        col += finalObj * (1.0 + pulse * 0.5);
    }
    
    // Output
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}