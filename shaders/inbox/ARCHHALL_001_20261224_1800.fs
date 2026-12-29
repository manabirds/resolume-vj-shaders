/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer4 / Main Visual] Infinite futuristic neon arch corridor with wet glossy mirror floor reflection.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioP = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    if (uv.y < 0.0) {
        uv.y = -uv.y + uReflectBlur * sin(uv.x * 20.0 + t);
    }
    
    vec2 p = uv * uScale;
    float z = 1.0 / (abs(p.y) + 0.1) + t * 2.0;
    float id = floor(z / uArchSpacing);
    float fZ = fract(z / uArchSpacing);
    
    float archDist = abs(abs(p.x) - (1.5 + sin(id) * 0.2));
    float arch = (1.0 - smoothstep(0.0, 0.05, archDist)) * smoothstep(0.0, 0.2, fZ);
    
    float fog = exp(-z * uFogDensity * 0.1);
    float pulse = 1.0 + audioP * 0.8;
    
    vec3 col = vec3(0.1, 0.8, 1.0) * arch * fog * uGlow * pulse;
    col += vec3(0.8, 0.2, 0.9) * arch * 0.5 * fog;
    
    if (uv.y < 0.0) {
        col *= 0.5;
    }
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
