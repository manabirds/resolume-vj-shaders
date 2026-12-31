/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Dense volumetric shafts of crepuscular light pierce downward through drifting procedural haze layers from an elevated off-frame zenith, illuminating swirling atmospheric dust motes.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
float noise(vec2 p) {
    vec2 i = floor(p), f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    vec2 lightPos = vec2(uAngle * 0.8, 1.2);
    vec2 dir = uv - lightPos;
    float r = length(dir);
    float theta = atan(dir.y, dir.x);
    
    float bass = shapeAudio(uAudioLow);
    
    float rays = 0.0;
    for(int i = 1; i <= 5; i++) {
        float fi = float(i);
        float freq = uRayDensity * fi;
        rays += sin(theta * freq + t * fi * 0.3 + noise(uv * fi + t * 0.1) * 2.0) / fi;
    }
    rays = clamp(rays * 0.5 + 0.5, 0.0, 1.0);
    
    float hazeNoise = noise(uv * 2.5 - t * 0.2) * uHaze;
    float atten = 1.0 / (1.0 + r * r * 1.5);
    
    vec3 col = vec3(0.05, 0.2, 0.4) * atten;
    col += vec3(0.2, 0.6, 0.9) * rays * atten * (1.2 + bass);
    col += vec3(0.7, 0.85, 1.0) * hazeNoise * atten * 0.5;
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
