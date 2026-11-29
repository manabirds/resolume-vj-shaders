/*{
  "DESCRIPTION": "Organic bioluminescent ferrofluid dynamics designed for atmospheric Layer 2 backgrounds.",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "biolumGlow", "TYPE": "float", "DEFAULT": 1.6, "MIN": 0.5, "MAX": 4.0 },
    { "NAME": "magneticPulse", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "edgeBrightness", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

vec2 hash2(vec2 p) {
    p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
    return -1.0 + 2.0 * fract(sin(p) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(dot(hash2(i + vec2(0.0, 0.0)), f - vec2(0.0, 0.0)),
                   dot(hash2(i + vec2(1.0, 0.0)), f - vec2(1.0, 0.0)), u.x),
               mix(dot(hash2(i + vec2(0.0, 1.0)), f - vec2(0.0, 1.0)),
                   dot(hash2(i + vec2(1.0, 1.0)), f - vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    mat2 rot = mat2(0.8, 0.6, -0.6, 0.8);
    for (int i = 0; i < 4; ++i) {
        v += a * noise(p);
        p = rot * p * 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.4;
    
    vec2 q = vec2(0.0);
    q.x = fbm(uv * fluidScale + vec2(t * 0.2, t * 0.3));
    q.y = fbm(uv * fluidScale + vec2(t * 0.5, -t * 0.2));
    
    vec2 r = vec2(0.0);
    r.x = fbm(uv * fluidScale + viscosity * q + vec2(1.7, 9.2) + t * 0.4);
    r.y = fbm(uv * fluidScale + viscosity * q + vec2(8.3, 2.8) + t * 0.3);
    
    float f = fbm(uv * fluidScale + r * (1.0 + magneticPulse * 1.5));
    
    float edge = smoothstep(0.0, 0.4, abs(f - 0.2)) * edgeBrightness;
    float ridge = pow(clamp(1.0 - abs(fbm(uv * 4.0 + r) * 2.0 - 1.0), 0.0, 1.0), 3.0);
    
    float hue = hueShift + f * 0.25 + length(r) * 0.15;
    vec3 baseColor = hsv2rgb(vec3(hue, 0.85, 0.12));
    vec3 glowColor = hsv2rgb(vec3(hue + 0.12, 0.8, 1.0)) * (ridge * biolumGlow + (1.0 - edge) * 0.4);
    
    vec3 finalColor = baseColor + glowColor;
    float dist = length(uv);
    finalColor *= smoothstep(1.5, 0.3, dist);
    
    gl_FragColor = vec4(finalColor, 1.0);
}