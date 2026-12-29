/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Rounded glowing neon arches march endlessly toward a crisp central vanishing point while a glossy wet mirror floor doubles every luminous curve in crisp perspective reflection. [Layer4 / Main Visual]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uArchSpacing", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uReflectBlur", "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.2 }, { "NAME": "uFogDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float depth = 1.0 / (abs(uv.y) + 0.05);
    float span = uv.x * depth;
    
    float t = TIME * uSpeed * 2.0 + phase * 6.2831853;
    float z = depth * uArchSpacing - t;
    
    float archId = floor(z);
    float fracZ = fract(z);
    
    float archShape = abs(span) - (1.5 - 0.2 * sin(archId));
    float archGlow = smoothstep(0.15, 0.0, abs(archShape)) * smoothstep(0.0, 0.2, fracZ);
    
    float bassBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    archGlow *= (1.0 + 2.0 * bassBoost);
    
    vec3 col = vec3(0.1, 0.7, 0.95) * archGlow * uGlow;
    if (uv.y < 0.0) {
        col *= 0.6 + 0.4 * sin(uv.x * 20.0 + t);
    }
    
    col *= exp(-depth * 0.1 * uFogDensity);
    col = (1.0 - exp(-col * 1.3));
    
    gl_FragColor = vec4(col, 1.0);
}
