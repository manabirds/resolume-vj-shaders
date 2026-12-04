/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Bright glossy 2.5D candy hearts, stars, and sparkles Pop VJ Overlay.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "shapeScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glossIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulseSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "rotSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rotate2D(float angle) {
    float s = sin(angle), c = cos(angle);
    return mat2(c, -s, s, c);
}

float sdHeart(vec2 p) {
    p.x = abs(p.x);
    if(p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35355;
    return sqrt(min(dot(p - vec2(0.00, 1.00), p - vec2(0.00, 1.00)),
                    dot(p - 0.5 * vec2(p.x + p.y, p.x + p.y), p - 0.5 * vec2(p.x + p.y, p.x + p.y)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r, float rf) {
    const vec2 k1 = vec2(0.80901699437, -0.58778525229);
    const vec2 k2 = vec2(-0.80901699437, 0.58778525229);
    p.x = abs(p.x);
    p -= 2.0 * max(dot(k1, p), 0.0) * k1;
    p -= 2.0 * max(dot(k2, p), 0.0) * k2;
    p.x = abs(p.x);
    p.y -= r;
    vec2 ba = rf * vec2(-k1.y, k1.x) - vec2(0.0, 1.0);
    float h = clamp(dot(p, ba) / dot(ba, ba), 0.0, r);
    return length(p - ba * h) * sign(p.y * ba.x - p.x * ba.y);
}

float sdSparkle(vec2 p, float r) {
    p = abs(p);
    return (p.x + p.y - r) * 0.7071;
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    vec3 finalColor = vec3(0.0);
    
    // Background Bokeh / Floating elements loop
    for (int i = 0; i < 8; i++) {
        float fi = float(i);
        float phase = t * 0.5 + fi * 1.57;
        vec2 pos = st;
        pos += vec2(sin(phase * 0.7) * 0.4, cos(phase * 0.9) * 0.3);
        pos *= rotate2D(t * rotSpeed * (mod(fi, 2.0) == 0.0 ? 1.0 : -1.0) + fi);
        
        float scale = (0.25 + 0.1 * sin(phase + fi)) * shapeScale;
        vec2 p = pos / scale;
        
        float d = 1.0;
        int shapeType = int(mod(fi, 3.0));
        if (shapeType == 0) {
            d = sdHeart(p * 0.8 + vec2(0.0, 0.35));
        } else if (shapeType == 1) {
            d = sdStar(p, 0.5, 0.45);
        } else {
            d = sdSparkle(p, 0.4);
        }
        
        d *= scale;
        
        // 2.5D Lighting & Gloss
        vec3 normal = normalize(vec3(-fract(d*10.0)+0.5, -fract(d*10.0)+0.5, 0.5));
        if (d < 0.0) {
            float h = clamp(-d * 4.0, 0.0, 1.0);
            normal = normalize(vec3(p * (1.0 - h), sqrt(max(0.0, 1.0 - h * h))));
        }
        
        vec3 lightDir = normalize(vec3(sin(t + fi), cos(t * 0.8 + fi), 1.2));
        float diff = max(dot(normal, lightDir), 0.0);
        vec3 viewDir = vec3(0.0, 0.0, 1.0);
        vec3 halfDir = normalize(lightDir + viewDir);
        float spec = pow(max(dot(normal, halfDir), 0.0), 32.0) * glossIntensity;
        float rim = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);
        
        vec3 baseHue = hsv2rgb(vec3(fract(hueShift + fi * 0.13 + t * 0.05), 0.75, 0.95));
        
        // Shape rendering
        float fill = smoothstep(0.005, -0.005, d);
        float edgeGlow = exp(-abs(d) * 15.0) * glossIntensity;
        
        vec3 shapeCol = baseHue * (diff * 0.7 + 0.4) + vec3(spec + rim * 0.6);
        finalColor = max(finalColor, shapeCol * fill + baseHue * edgeGlow * 0.6);
    }
    
    // Center Pulsing Hero Candy Heart
    vec2 centerPos = st * (1.1 + 0.15 * sin(t * pulseSpeed * 2.0)) / shapeScale;
    float heroD = sdHeart(centerPos * 1.5 + vec2(0.0, 0.4)) * 0.67;
    
    if (heroD < 0.05) {
        vec2 hp = centerPos * 1.5 + vec2(0.0, 0.4);
        float h = clamp(-heroD * 6.0, 0.0, 1.0);
        vec3 norm = normalize(vec3(hp * (1.0 - h), sqrt(max(0.0, 1.0 - h * h))));
        vec3 lDir = normalize(vec3(sin(t*2.0), cos(t*1.5), 1.0));
        float diff = max(dot(norm, lDir), 0.0);
        float spec = pow(max(dot(norm, normalize(lDir + vec3(0.0,0.0,1.0))), 0.0), 40.0) * glossIntensity * 1.2;
        float rim = pow(1.0 - max(dot(norm, vec3(0.0,0.0,1.0)), 0.0), 2.5);
        
        vec3 heroHue = hsv2rgb(vec3(fract(hueShift + t * 0.1), 0.8, 1.0));
        float fill = smoothstep(0.005, -0.005, heroD);
        vec3 heroCol = heroHue * (diff * 0.6 + 0.5) + vec3(spec + rim * 0.8);
        finalColor = mix(finalColor, heroCol, fill);
    }
    float heroGlow = exp(-abs(heroD) * 10.0) * glossIntensity * 0.8;
    finalColor += hsv2rgb(vec3(fract(hueShift + t * 0.1), 0.6, 1.0)) * heroGlow;

    // Sparkle overlay
    vec2 spSt = st * 8.0 * sparkleDensity;
    vec2 spId = floor(spSt);
    vec2 spGv = fract(spSt) - 0.5;
    float n = sin(dot(spId, vec2(12.9898, 78.233))) * 43758.5453;
    float sparkT = fract(n + t * 1.5);
    float sparkSize = sin(sparkT * PI) * 0.3;
    float sparkD = sdSparkle(spGv, sparkSize);
    float spark = smoothstep(0.02, 0.0, sparkD);
    finalColor += vec3(spark) * hsv2rgb(vec3(fract(n), 0.3, 1.0)) * glossIntensity;

    // Tone-mapping and Layer 3 Alpha output
    finalColor = clamp(finalColor, 0.0, 1.0);
    float alpha = clamp(max(finalColor.r, max(finalColor.g, finalColor.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(finalColor, alpha);
}