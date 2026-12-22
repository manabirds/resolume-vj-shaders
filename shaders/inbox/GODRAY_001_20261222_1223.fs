/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Volumetric Atmospheric God Rays Loop",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash12(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash12(i + vec2(0.0, 0.0)), hash12(i + vec2(1.0, 0.0)), u.x),
               mix(hash12(i + vec2(0.0, 1.0)), hash12(i + vec2(1.0, 1.0)), u.x), u.y);
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tCirc = vec2(cos(t), sin(t));
    
    vec2 lightPos = vec2(uAngle * 1.2, 0.85);
    vec2 delta = uv - lightPos;
    float r = length(delta);
    float theta = atan(delta.y, delta.x);
    
    // Angular noise for crepuscular rays
    float ray = sin(theta * uRayDensity + tCirc.x * 2.0) * 0.5 + 0.5;
    ray += sin(theta * (uRayDensity * 1.8) - tCirc.y * 3.0) * 0.25;
    ray = pow(ray, 2.5);
    
    // 2D Haze Smoke
    vec2 hazeUV = uv * 2.0 + vec2(tCirc.x * 0.2, tCirc.y * 0.2);
    float haze = fbm(hazeUV) * uHaze;
    
    // Distance falloff
    float falloff = 1.0 / (1.0 + r * 2.5);
    float beamFlash = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    float intensity = ray * haze * falloff * (1.2 + beamFlash * 1.5);
    
    vec3 deepSky = vec3(0.03, 0.05, 0.15);
    vec3 rayColor = mix(vec3(0.0, 0.6, 0.9), vec3(1.0, 0.9, 0.7), smoothstep(0.0, 0.8, intensity));
    
    vec3 col = deepSky + rayColor * intensity;
    gl_FragColor = vec4(col, 1.0);
}
