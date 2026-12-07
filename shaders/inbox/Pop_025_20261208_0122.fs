/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scaleSize", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "density", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] } ] }*/

#define PI 3.14159265

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdHeart(vec2 p) {
    p.y -= 0.1;
    float x = abs(p.x);
    float y = p.y;
    if (y + x > 1.0)
        return sqrt(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0))) - 0.5;
    return sqrt(min(dot(p - vec2(-0.5, 0.5), p - vec2(-0.5, 0.5)), dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5)))) - 0.5;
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
    
    float t = TIME * speed * 0.5;
    float pulse = 1.0 + 0.15 * audioBass * sin(phase * 2.0 * PI);
    
    vec3 col = vec3(0.0);
    
    for (float i = 0.0; i < 4.0; i++) {
        vec2 p = uv;
        float id = i + 1.0;
        p *= density + i * 1.5;
        p.y += t * (1.0 + i * 0.5);
        p.x += sin(t * 0.5 + i) * 0.5;
        
        vec2 ip = floor(p);
        p = fract(p) - 0.5;
        
        float d = 99.0;
        vec3 shapeCol = vec3(0.0);
        
        float type = mod(ip.x * 7.0 + ip.y * 3.0 + i, 3.0);
        if (type < 1.0) {
            d = sdHeart(p * 1.2);
            shapeCol = primaryColor.rgb;
        } else if (type < 2.0) {
            d = sdStar5(p, 0.4, 0.5);
            shapeCol = hsv2rgb(vec3(fract(hueShift + ip.x * 0.1 + t * 0.1), 0.8, 1.0));
        } else {
            d = length(p) - 0.3;
            shapeCol = hsv2rgb(vec3(fract(hueShift + 0.5 + ip.y * 0.1), 0.8, 1.0));
        }
        
        float glow = smoothstep(0.1, -0.05, d) * glowIntensity * pulse;
        float specular = smoothstep(0.02, -0.02, d - 0.05);
        
        vec3 currentLayer = shapeCol * glow + vec3(specular * 0.5);
        col += currentLayer;
    }
    
    col += vec3(0.1, 0.05, 0.2) * (audioVolume * 0.5);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}