/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer4] Deep-space ionized nebula clouds and stardust field visual",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    vec2 u = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), u.x),
               mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), u.x), u.y);
}

vec3 rotateHue(vec3 col, float shift) {
    vec3 k = vec3(0.57735);
    float c = cos(shift * 6.2831853);
    float s = sin(shift * 6.2831853);
    return col * c + cross(k, col) * s + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioBoost = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);

    vec2 p = uv * uScale;
    mat2 rot = mat2(cos(0.5), -sin(0.5), sin(0.5), cos(0.5));
    
    float gas = 0.0;
    float amp = 0.5;
    vec2 sp = p + vec2(cos(loopT), sin(loopT)) * 0.4;
    for (int i = 0; i < 4; i++) {
        gas += amp * noise(sp);
        sp = rot * sp * 2.02;
        amp *= 0.5;
    }

    float filament = pow(1.0 - abs(gas * 2.0 - 1.0), 3.0) * uDensity;
    vec3 baseCol = mix(vec3(0.03, 0.05, 0.2), vec3(0.4, 0.05, 0.5), gas);
    vec3 filCol = mix(vec3(0.0, 0.8, 0.9), vec3(1.0, 0.8, 0.3), filament * 0.7);
    vec3 col = baseCol + filCol * filament * (1.0 + audioBoost * 0.6);

    vec2 starCoord = uv * 35.0;
    vec2 starGrid = floor(starCoord);
    float starRnd = hash21(starGrid);
    float starBlink = sin(loopT * 3.0 + starRnd * 6.2831853) * 0.5 + 0.5;
    float starDist = length(fract(starCoord) - vec2(0.5));
    float star = smoothstep(0.08, 0.0, starDist) * step(0.92, starRnd) * starBlink * uStarfield;
    col += vec3(star);

    col = rotateHue(col, hueShift);
    gl_FragColor = vec4(col, 1.0);
}
