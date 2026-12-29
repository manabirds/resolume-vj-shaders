/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A symmetrical corridor of glowing rounded neon arches recedes into infinite perspective while casting crisp inverted reflections across a dark glossy wet floor. [Layer4 / Main Visual]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 4.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 2.0 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.8, 8.0);
    float audioL = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float audioM = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    float horizon = 0.0;
    bool isFloor = uv.y < horizon;
    
    vec2 p = uv;
    if (isFloor) {
        p.y = horizon + (horizon - p.y) + uReflectBlur * sin(p.x * 20.0 + t * 5.0);
    }
    
    float zDist = abs(p.y - horizon);
    if (zDist > 0.001) {
        float z = uArchSpacing / zDist + t * 2.0;
        float id = floor(z);
        float f = fract(z);
        
        float archX = p.x / zDist * uScale;
        float archY = (p.y - horizon) * 2.0 - 0.2;
        float archSdf = length(max(abs(vec2(abs(archX), archY)) - vec2(0.8, 0.5), 0.0)) - 0.15;
        
        float intensity = smoothstep(0.05, 0.0, abs(archSdf)) * (1.0 / (1.0 + z * 0.15));
        intensity *= (1.0 + 0.8 * audioL);
        
        vec3 archCol = mix(vec3(0.05, 0.8, 1.0), vec3(0.9, 0.1, 0.8), sin(id + t) * 0.5 + 0.5);
        col += archCol * intensity * uGlow;
    }
    
    if (isFloor) {
        col *= vec3(0.2, 0.4, 0.7);
        col += vec3(0.0, 0.1, 0.2);
    }
    
    float fog = exp(-abs(uv.y - horizon) * uFogDensity * 5.0);
    col = mix(vec3(0.01, 0.02, 0.04), col, fog);
    col = (1.0 - exp(-col * 1.3));
    
    gl_FragColor = vec4(col, 1.0);
}
