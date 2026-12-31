/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Coiling logarithmic spiral arms of charged plasma spin continuously across the entire frame, twisting glowing filaments inward toward an endless hypnotic depth core.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uArms",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 2.0,
      "MAX": 8.0
    },
    {
      "NAME": "uSpiral",
      "TYPE": "float",
      "DEFAULT": 3.5,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.3,
      "MIN": 0.4,
      "MAX": 2.8
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ],
  "CREDIT": "Expert VJ Programmer",
  "TYPE": "FF_SOURCE"
}*/
precision mediump float;

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioBoost = 1.0 + 0.5 * shapeAudio(uAudioLow);
    
    float r = max(length(uv), 0.001);
    float theta = atan(uv.y, uv.x);
    
    float logSp = log(r) * uSpiral - theta * uArms + t * audioBoost;
    float plasma = sin(logSp) * cos(r * 5.0 - t * 2.0);
    
    vec3 col = mix(
        vec3(0.05, 0.2, 0.8),
        vec3(0.0, 0.9, 1.0),
        abs(plasma)
    );
    col += vec3(0.8, 0.1, 0.9) * pow(1.0 - abs(plasma), 2.5) * uGlow;
    col = col / (1.0 + col);
    
    gl_FragColor = vec4(col, 1.0);
}
