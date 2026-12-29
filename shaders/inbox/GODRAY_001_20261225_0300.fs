/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Volumetric crepuscular god rays piercing through atmospheric haze.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
const float PI = 3.141592653589793;

float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
               mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);

    float loopProg = mod(TIME * speed * 0.1, 1.0);
    float t = loopProg * 2.0 * PI;

    float aAudio = pow(clamp(audioBass * 0.7 + uAudioLow * 0.3, 0.0, 1.0), 2.5);

    vec2 rayPos = uv - vec2(uAngle, 1.0);
    float r = length(rayPos);
    float theta = atan(rayPos.y, rayPos.x);

    float rays = sin(theta * uRayDensity + t * 2.0) * 0.5 + 0.5;
    rays *= sin(theta * uRayDensity * 0.5 - t);
    rays = pow(max(rays, 0.0), 2.0);

    float hazeNoise = noise(uv * uHaze + vec2(t * 0.2, -t * 0.5));

    float falloff = smoothstep(1.8, 0.1, r);
    float beam = rays * hazeNoise * falloff * (1.2 + aAudio * 1.5);

    vec3 col = vec3(0.0);
    vec3 colIndigo = vec3(0.05, 0.05, 0.2);
    vec3 colCyan = vec3(0.1, 0.6, 0.9);
    vec3 colGold = vec3(1.0, 0.9, 0.7);

    col = mix(colIndigo, colCyan, beam);
    col += colGold * pow(beam, 3.0) * 0.8;

    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
